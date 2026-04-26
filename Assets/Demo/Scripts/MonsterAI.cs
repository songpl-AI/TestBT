using UnityEngine;
using BehaviorTree;

namespace BehaviorTree.Demo
{
    /// <summary>
    /// 怪物AI控制器
    ///
    /// 功能说明：
    /// - 使用行为树驱动怪物的AI决策
    /// - 支持两种主要状态：追击玩家 和 巡逻
    /// - 追击优先级高于巡逻
    ///
    /// 使用方法：
    /// 1. 将此脚本挂载到怪物GameObject上
    /// 2. 在Inspector中设置各项参数
    /// 3. 运行游戏，怪物将自动执行行为树
    ///
    /// 行为树结构：
    /// Selector（选择优先级最高的分支）
    /// ├── Sequence（追击攻击序列）
    /// │   ├── IsPlayerInRangeCondition - 检测玩家是否在范围内
    /// │   ├── ChasePlayerAction - 追逐玩家
    /// │   └── AttackPlayerAction - 攻击玩家
    /// └── Sequence（巡逻序列）
    ///     ├── PatrolAction - 巡逻移动
    ///     └── IdleAction - 待机
    /// </summary>
    public class MonsterAI : BehaviorTreeRunner
    {
        #region 怪物属性设置

        [Header("=== 怪物基础设置 ===")]

        /// <summary>
        /// 感知范围：能发现玩家的最大距离
        /// 超过这个距离，怪物将忽略玩家
        /// </summary>
        [SerializeField] private float detectionRange = 10f;

        /// <summary>
        /// 追逐速度：追击玩家时的移动速度
        /// </summary>
        [SerializeField] private float chaseSpeed = 4f;

        /// <summary>
        /// 停止距离：认为"到达目标"的最大距离
        /// 追逐时距离小于此值会停止追逐
        /// </summary>
        [SerializeField] private float stopDistance = 1.5f;

        /// <summary>
        /// 攻击范围：能够攻击玩家的最大距离
        /// 距离大于此值无法攻击
        /// </summary>
        [SerializeField] private float attackRange = 2f;

        /// <summary>
        /// 每次攻击造成的伤害值
        /// </summary>
        [SerializeField] private int attackDamage = 10;

        #endregion

        #region 巡逻设置

        [Header("=== 巡逻设置 ===")]

        /// <summary>
        /// 巡逻速度：在没有发现玩家时的移动速度
        /// 通常比追逐速度慢
        /// </summary>
        [SerializeField] private float patrolSpeed = 2f;

        /// <summary>
        /// 巡逻半径：以起点为中心，巡逻范围的半径
        /// 怪物会在这个范围内随机移动
        /// </summary>
        [SerializeField] private float patrolRadius = 8f;

        #endregion

        #region 调试设置

        [Header("=== 调试 ===")]

        /// <summary>
        /// 是否在Scene视图中显示调试辅助图标
        /// </summary>
        [SerializeField] private bool showGizmos = true;

        #endregion

        /// <summary>
        /// 巡逻中心点（怪物开始巡逻的位置）
        /// 用于限制巡逻范围
        /// </summary>
        private Vector3 patrolCenter;

        /// <summary>
        /// Unity Start生命周期函数
        /// 用于初始化行为树
        /// </summary>
        protected override void Start()
        {
            // 记录巡逻中心点
            // 这是怪物开始巡逻的位置，巡逻范围以此为中心
            patrolCenter = transform.position;

            // 构建行为树
            Node root = BuildMonsterTree();

            // 将构建好的行为树根节点设置到运行器
            SetRoot(root);

            // 调用基类的Start方法，开始执行行为树
            base.Start();

            Debug.Log("[MonsterAI] 行为树初始化完成");
        }

        /// <summary>
        /// 构建怪物AI的行为树
        ///
        /// 行为树结构说明：
        ///
        /// Selector（选择节点）：
        /// - 按顺序检查子节点，返回第一个不是Failure的结果
        /// - 通常放在根节点，实现"优先级"逻辑
        ///
        /// Sequence（顺序节点）：
        /// - 从左到右依次执行子节点
        /// - 遇到Failure立即停止并返回Failure
        /// - 全部成功才返回Success
        ///
        /// 当前逻辑：
        /// 1. Selector首先检查"追击攻击"Sequence
        /// 2. 如果玩家在检测范围内 → 执行追击和攻击
        /// 3. 如果玩家不在范围内 → "追击攻击"Sequence失败
        /// 4. Selector尝试第二个子节点："巡逻"Sequence
        /// 5. 执行巡逻和待机行为
        /// </summary>
        private Node BuildMonsterTree()
        {
            // ========================================
            // 第一层：Selector（选择优先级最高的分支）
            // ========================================
            // Selector会依次尝试子节点：
            // - 如果子节点返回Success或Running，立即返回该结果
            // - 只有子节点返回Failure时，才会继续下一个子节点
            //
            // 这实现了"优先级"逻辑：
            // - 如果能追击/攻击，就执行追击/攻击
            // - 只有无法追击/攻击时，才执行巡逻
            var root = new SelectorNode();

            // ========================================
            // 第二层：追击攻击 Sequence
            // ========================================
            // Sequence会依次执行子节点：
            // - 遇到Failure立即停止，返回Failure
            // - 遇到Running立即返回Running
            // - 全部成功才返回Success
            //
            // 这实现了"且"逻辑：
            // - 玩家必须在检测范围内 AND
            // - 必须能追上玩家 AND
            // - 必须能攻击到玩家
            // 三个条件都满足才执行攻击
            var chaseSequence = new SequenceNode();

            // ---- 子节点1：检测玩家 ----
            // 这是一个条件节点，不执行具体行为
            // 只检查玩家是否在感知范围内
            var detectCondition = new IsPlayerInRangeCondition();
            detectCondition.detectionRange = detectionRange;  // 设置检测范围
            detectCondition.ownerTransform = transform;       // 传入怪物自身Transform

            // ---- 子节点2：追逐玩家 ----
            // 这是一个行为节点，实际执行移动逻辑
            // 会持续返回Running直到到达目标
            var chaseAction = new ChasePlayerAction();
            chaseAction.chaseSpeed = chaseSpeed;            // 设置追逐速度
            chaseAction.stopDistance = stopDistance;        // 设置停止距离
            chaseAction.ownerTransform = transform;          // 传入怪物自身Transform

            // ---- 子节点3：攻击玩家 ----
            // 这是一个行为节点，执行攻击逻辑
            // 有冷却时间，返回Running表示冷却中
            var attackAction = new AttackPlayerAction();
            attackAction.attackRange = attackRange;         // 设置攻击范围
            attackAction.attackDamage = attackDamage;       // 设置伤害值
            attackAction.ownerTransform = transform;         // 传入怪物自身Transform

            // 将检测、追逐、攻击按顺序添加到Sequence
            chaseSequence.AddChild(detectCondition);
            chaseSequence.AddChild(chaseAction);
            chaseSequence.AddChild(attackAction);

            // ========================================
            // 第二层：巡逻 Sequence
            // ========================================
            // 如果无法执行追击（玩家太远或无法追上）
            // 就执行巡逻行为
            var patrolSequence = new SequenceNode();

            // ---- 子节点1：巡逻移动 ----
            // 在指定范围内随机移动
            var patrolAction = new PatrolAction();
            patrolAction.patrolSpeed = patrolSpeed;        // 设置巡逻速度
            patrolAction.patrolRadius = patrolRadius;       // 设置巡逻范围
            patrolAction.ownerTransform = transform;        // 传入怪物自身Transform

            // ---- 子节点2：待机 ----
            // 巡逻点到达后短暂待机
            var idleAction = new IdleAction();

            // 将巡逻和待机添加到Sequence
            patrolSequence.AddChild(patrolAction);
            patrolSequence.AddChild(idleAction);

            // ========================================
            // 最终组装
            // ========================================
            // 将两个Sequence添加到Selector
            // Selector会优先尝试追击攻击，失败后尝试巡逻
            root.AddChild(chaseSequence);   // 优先：追击攻击
            root.AddChild(patrolSequence);  // 其次：巡逻待机

            return root;
        }

        /// <summary>
        /// 在Scene视图中绘制调试辅助图标
        /// 帮助开发者直观看到各项范围
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            // 如果没有开启调试，不绘制任何东西
            if (!showGizmos) return;

            // 绘制感知范围（黄色球体）
            // 玩家进入这个范围就会被发现
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);

            // 绘制攻击范围（红色球体）
            // 只有在这个范围内才能攻击玩家
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);

            // 绘制巡逻范围（青色球体）
            // 怪物会在这个范围内巡逻
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(patrolCenter, patrolRadius);
        }
    }
}
