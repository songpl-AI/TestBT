using UnityEngine;
using BehaviorTree;

namespace BehaviorTree.Demo
{
    /// <summary>
    /// 条件节点：检测玩家是否在怪物感知范围内
    ///
    /// 行为树逻辑：
    /// 这个条件节点会被 Sequence 节点调用
    /// - 如果玩家在检测范围内，返回 Success
    /// - 如果玩家不在检测范围内，返回 Failure
    ///
    /// 使用场景：
    /// 通常作为 Selector 的第一个子节点，用于判断是否需要切换到"追击"行为
    /// </summary>
    public class IsPlayerInRangeCondition : ConditionNode
    {
        /// <summary>
        /// 感知范围（检测半径）
        /// </summary>
        public float detectionRange = 10f;

        /// <summary>
        /// 玩家Transform引用
        /// </summary>
        public Transform playerTransform;

        /// <summary>
        /// 拥有这个节点的怪物Transform（用于计算距离）
        /// </summary>
        public Transform ownerTransform;

        protected override NodeState OnExecute()
        {
            // 如果没有玩家引用，尝试通过Tag查找
            if (playerTransform == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    playerTransform = player.transform;
            }

            // 如果仍然找不到玩家或没有拥有者，返回失败
            if (playerTransform == null || ownerTransform == null)
                return NodeState.Failure;

            // 计算怪物与玩家之间的距离
            float distance = Vector3.Distance(ownerTransform.position, playerTransform.position);

            // 判断玩家是否在感知范围内
            if (distance <= detectionRange)
            {
                Debug.Log($"[Detect] 玩家在范围内: {distance:F2}");
                return NodeState.Success;
            }

            Debug.Log($"[Detect] 玩家不在范围内: {distance:F2}");
            return NodeState.Failure;
        }
    }

    /// <summary>
    /// 行为节点：追踪玩家
    ///
    /// 行为树逻辑：
    /// - 如果与玩家距离小于 stopDistance，到达目标返回 Success
    /// - 否则向玩家方向移动，返回 Running（需要继续执行）
    ///
    /// 重要：返回 Running 而不是 Success！
    /// 因为追逐是一个持续行为，需要多帧才能完成
    /// 如果返回 Success，Sequence 会认为这个行为已完成，跳到下一个节点（攻击）
    /// </summary>
    public class ChasePlayerAction : ActionNode
    {
        /// <summary>
        /// 追逐速度
        /// </summary>
        public float chaseSpeed = 4f;

        /// <summary>
        /// 停止距离（认为"到达"目标的距离）
        /// </summary>
        public float stopDistance = 1.5f;

        /// <summary>
        /// 玩家Transform引用
        /// </summary>
        public Transform playerTransform;

        /// <summary>
        /// 拥有这个节点的怪物Transform
        /// </summary>
        public Transform ownerTransform;

        protected override NodeState OnExecute()
        {
            // 查找玩家
            if (playerTransform == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    playerTransform = player.transform;
            }

            // 检查引用有效性
            if (playerTransform == null || ownerTransform == null)
                return NodeState.Failure;

            // 计算与玩家的距离
            float distance = Vector3.Distance(ownerTransform.position, playerTransform.position);

            // 如果已经到达目标位置（足够近），停止追逐
            if (distance <= stopDistance)
            {
                Debug.Log("[Chase] 到达目标，停止追逐");
                return NodeState.Success;  // 到达目标，追逐完成
            }

            // 计算朝向玩家的方向向量（只取水平方向）
            Vector3 direction = (playerTransform.position - ownerTransform.position).normalized;
            direction.y = 0;  // 保持原有高度，不上下移动

            // 移动怪物朝玩家方向前进
            ownerTransform.position += direction * chaseSpeed * Time.deltaTime;

            Debug.Log($"[Chase] 追逐中，距离: {distance:F2}");

            // 返回 Running 表示追逐还在进行中
            // 这样行为树会在下一帧继续执行这个节点
            return NodeState.Running;
        }
    }

    /// <summary>
    /// 行为节点：攻击玩家
    ///
    /// 行为树逻辑：
    /// - 如果距离太远，返回 Failure（ Selector 会尝试其他方案）
    /// - 如果冷却中，返回 Running（持续等待）
    /// - 否则执行攻击，返回 Success
    ///
    /// 使用场景：
    /// 放在 ChasePlayerAction 之后，只有追上玩家后才能攻击
    /// </summary>
    public class AttackPlayerAction : ActionNode
    {
        /// <summary>
        /// 攻击冷却时间（秒）
        /// </summary>
        public float attackCooldown = 1.5f;

        /// <summary>
        /// 攻击范围（能够攻击到玩家的最大距离）
        /// </summary>
        public float attackRange = 2f;

        /// <summary>
        /// 玩家Transform引用
        /// </summary>
        public Transform playerTransform;

        /// <summary>
        /// 拥有这个节点的怪物Transform
        /// </summary>
        public Transform ownerTransform;

        /// <summary>
        /// 每次攻击造成的伤害值
        /// </summary>
        public int attackDamage = 10;

        /// <summary>
        /// 上次攻击的时间（用于冷却计算）
        /// </summary>
        private float lastAttackTime = -999f;

        protected override NodeState OnExecute()
        {
            // 查找玩家
            if (playerTransform == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    playerTransform = player.transform;
            }

            // 检查引用有效性
            if (playerTransform == null || ownerTransform == null)
                return NodeState.Failure;

            // 计算与玩家的距离
            float distance = Vector3.Distance(ownerTransform.position, playerTransform.position);

            // 距离太远，无法攻击，返回 Failure
            // 这样 Selector 会认为这个方案不可行，可能回到巡逻或其他行为
            if (distance > attackRange)
            {
                Debug.Log("[Attack] 玩家距离太远");
                return NodeState.Failure;
            }

            // 检查冷却：如果距离上次攻击时间还不够，返回 Running
            // Running 表示"正在冷却中"，下一帧继续检查
            if (Time.time - lastAttackTime < attackCooldown)
            {
                Debug.Log("[Attack] 冷却中...");
                return NodeState.Running;
            }

            // 执行攻击！
            lastAttackTime = Time.time;
            Debug.Log($"[Attack] 攻击玩家！造成 {attackDamage} 点伤害");

            return NodeState.Success;
        }
    }

    /// <summary>
    /// 行为节点：巡逻
    ///
    /// 行为树逻辑：
    /// - 在巡逻中心点附近随机选择目标点
    /// - 向目标点移动，直到到达（距离小于0.5）
    /// - 到达后选择新的巡逻点，返回 Success
    /// - 移动过程中返回 Running
    ///
    /// 特点：
    /// - 巡逻是持续行为，需要多帧完成
    /// - 使用 Running 表示"还在移动"
    /// - 到达目标点后返回 Success，让 Sequence 可以执行下一个节点
    /// </summary>
    public class PatrolAction : ActionNode
    {
        /// <summary>
        /// 巡逻移动速度
        /// </summary>
        public float patrolSpeed = 2f;

        /// <summary>
        /// 巡逻半径（以起始点为中心，巡逻范围的大小）
        /// </summary>
        public float patrolRadius = 8f;

        /// <summary>
        /// 拥有这个节点的怪物Transform
        /// </summary>
        public Transform ownerTransform;

        /// <summary>
        /// 巡逻中心点（怪物开始巡逻的位置）
        /// </summary>
        private Vector3 patrolCenter;

        /// <summary>
        /// 当前巡逻目标点
        /// </summary>
        private Vector3 currentPatrolPoint;

        /// <summary>
        /// 是否已经有巡逻目标点
        /// </summary>
        private bool hasPatrolPoint = false;

        /// <summary>
        /// 是否已初始化
        /// </summary>
        private bool initialized = false;

        protected override NodeState OnExecute()
        {
            // 初始化：设置巡逻中心和第一个目标点
            if (!initialized && ownerTransform != null)
            {
                patrolCenter = ownerTransform.position;
                NewPatrolPoint();
                initialized = true;
            }

            // 如果没有目标点，生成一个新的
            if (!hasPatrolPoint)
                NewPatrolPoint();

            // 检查引用有效性
            if (ownerTransform == null)
                return NodeState.Failure;

            // 计算到当前巡逻点的距离
            float distance = Vector3.Distance(ownerTransform.position, currentPatrolPoint);

            // 到达巡逻点（足够近）
            if (distance <= 0.5f)
            {
                Debug.Log("[Patrol] 到达巡逻点，切换下一个");
                NewPatrolPoint();  // 生成新的巡逻点
                return NodeState.Success;  // 到达目标，巡逻完成
            }

            // 计算朝向目标点的方向
            Vector3 direction = (currentPatrolPoint - ownerTransform.position).normalized;
            direction.y = 0;  // 保持水平移动

            // 向目标点移动
            ownerTransform.position += direction * patrolSpeed * Time.deltaTime;

            Debug.Log($"[Patrol] 巡逻中...");
            return NodeState.Running;  // 还在移动中，继续执行
        }

        /// <summary>
        /// 生成新的随机巡逻目标点
        /// 在 patrolCenter 为中心，patrolRadius 为半径的范围内随机选择
        /// </summary>
        private void NewPatrolPoint()
        {
            currentPatrolPoint = patrolCenter + new Vector3(
                Random.Range(-patrolRadius, patrolRadius),  // X轴随机偏移
                0,                                           // Y轴保持不变（地面巡逻）
                Random.Range(-patrolRadius, patrolRadius)   // Z轴随机偏移
            );
            hasPatrolPoint = true;
        }
    }

    /// <summary>
    /// 行为节点：待机
    ///
    /// 行为树逻辑：
    /// - 什么都不做，返回 Success
    ///
    /// 使用场景：
    /// 通常放在 Sequence 最后，当巡逻结束后进入待机状态
    /// 或者作为最低优先级的行为（什么都不会时执行待机）
    /// </summary>
    public class IdleAction : ActionNode
    {
        protected override NodeState OnExecute()
        {
            Debug.Log("[Idle] 待机中...");
            return NodeState.Success;
        }
    }
}
