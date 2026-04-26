using UnityEngine;
using BehaviorTree;

namespace BehaviorTree.Demo
{
    /// <summary>
    /// 条件：玩家是否在检测范围内
    /// </summary>
    public class IsPlayerInRangeCondition : ConditionNode
    {
        [SerializeField] private float detectionRange = 10f;
        [SerializeField] private Transform playerTransform;

        protected override NodeState OnExecute()
        {
            if (playerTransform == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    playerTransform = player.transform;
            }

            if (playerTransform == null)
                return NodeState.Failure;

            float distance = Vector3.Distance(transform.position, playerTransform.position);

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
    /// 行为：追踪玩家
    /// </summary>
    public class ChasePlayerAction : ActionNode
    {
        [SerializeField] private float chaseSpeed = 4f;
        [SerializeField] private float stopDistance = 1.5f;
        [SerializeField] private Transform playerTransform;

        protected override NodeState OnExecute()
        {
            if (playerTransform == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    playerTransform = player.transform;
            }

            if (playerTransform == null)
                return NodeState.Failure;

            float distance = Vector3.Distance(transform.position, playerTransform.position);

            if (distance <= stopDistance)
            {
                Debug.Log("[Chase] 到达目标，停止追逐");
                return NodeState.Success;
            }

            Vector3 direction = (playerTransform.position - transform.position).normalized;
            transform.position += direction * chaseSpeed * Time.deltaTime;

            Debug.Log($"[Chase] 追逐中，距离: {distance:F2}");

            return NodeState.Success;
        }
    }

    /// <summary>
    /// 行为：攻击玩家
    /// </summary>
    public class AttackPlayerAction : ActionNode
    {
        [SerializeField] private float attackCooldown = 1.5f;
        [SerializeField] private float attackRange = 2f;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private int attackDamage = 10;

        private float lastAttackTime = -999f;

        protected override NodeState OnExecute()
        {
            if (playerTransform == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    playerTransform = player.transform;
            }

            if (playerTransform == null)
                return NodeState.Failure;

            float distance = Vector3.Distance(transform.position, playerTransform.position);

            if (distance > attackRange)
            {
                Debug.Log("[Attack] 玩家距离太远");
                return NodeState.Failure;
            }

            if (Time.time - lastAttackTime < attackCooldown)
            {
                Debug.Log("[Attack] 冷却中...");
                return NodeState.Running;
            }

            lastAttackTime = Time.time;
            Debug.Log($"[Attack] 攻击玩家！造成 {attackDamage} 点伤害");

            return NodeState.Success;
        }
    }

    /// <summary>
    /// 行为：巡逻
    /// </summary>
    public class PatrolAction : ActionNode
    {
        [SerializeField] private float patrolSpeed = 2f;
        [SerializeField] private float patrolRadius = 8f;
        [SerializeField] private Transform monsterTransform;

        private Vector3 patrolCenter;
        private Vector3 currentPatrolPoint;
        private bool hasPatrolPoint = false;

        void Start()
        {
            if (monsterTransform == null)
                monsterTransform = transform;

            patrolCenter = monsterTransform.position;
            NewPatrolPoint();
        }

        protected override NodeState OnExecute()
        {
            if (!hasPatrolPoint)
                NewPatrolPoint();

            float distance = Vector3.Distance(monsterTransform.position, currentPatrolPoint);

            if (distance <= 0.5f)
            {
                Debug.Log("[Patrol] 到达巡逻点，切换下一个");
                NewPatrolPoint();
                return NodeState.Success;
            }

            Vector3 direction = (currentPatrolPoint - monsterTransform.position).normalized;
            monsterTransform.position += direction * patrolSpeed * Time.deltaTime;

            Debug.Log($"[Patrol] 巡逻中...");
            return NodeState.Running;
        }

        private void NewPatrolPoint()
        {
            currentPatrolPoint = patrolCenter + new Vector3(
                Random.Range(-patrolRadius, patrolRadius),
                0,
                Random.Range(-patrolRadius, patrolRadius)
            );
            hasPatrolPoint = true;
        }
    }

    /// <summary>
    /// 行为：待机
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
