using UnityEngine;
using BehaviorTree;

namespace BehaviorTree.Demo
{
    /// <summary>
    /// 怪物AI - 使用行为树
    /// </summary>
    public class MonsterAI : BehaviorTreeRunner
    {
        [Header("怪物设置")]
        [SerializeField] private float detectionRange = 10f;
        [SerializeField] private float chaseSpeed = 4f;
        [SerializeField] private float stopDistance = 1.5f;
        [SerializeField] private float attackRange = 2f;
        [SerializeField] private int attackDamage = 10;

        [Header("巡逻设置")]
        [SerializeField] private float patrolSpeed = 2f;
        [SerializeField] private float patrolRadius = 8f;

        [Header("调试")]
        [SerializeField] private bool showGizmos = true;

        private Vector3 patrolCenter;

        protected override void Start()
        {
            patrolCenter = transform.position;

            // 构建行为树
            Node root = BuildMonsterTree();

            SetRoot(root);

            base.Start();
        }

        private Node BuildMonsterTree()
        {
            // Selector (优先级：追踪攻击 > 巡逻)
            // ├── Sequence (追踪攻击)
            // │   ├── Condition: 玩家在检测范围内？
            // │   ├── Action: 追踪玩家
            // │   └── Action: 攻击玩家
            // └── Sequence (巡逻)
            //     ├── Action: 巡逻
            //     └── Action: 待机

            var root = new SelectorNode();

            // 追踪攻击 Sequence
            var chaseSequence = new SequenceNode();

            var detectCondition = new IsPlayerInRangeCondition();
            detectCondition.detectionRange = detectionRange;
            detectCondition.transform = transform;

            var chaseAction = new ChasePlayerAction();
            chaseAction.chaseSpeed = chaseSpeed;
            chaseAction.stopDistance = stopDistance;
            chaseAction.transform = transform;

            var attackAction = new AttackPlayerAction();
            attackAction.attackRange = attackRange;
            attackAction.attackDamage = attackDamage;
            attackAction.transform = transform;

            chaseSequence.AddChild(detectCondition);
            chaseSequence.AddChild(chaseAction);
            chaseSequence.AddChild(attackAction);

            // 巡逻 Sequence
            var patrolSequence = new SequenceNode();

            var patrolAction = new PatrolAction();
            patrolAction.patrolSpeed = patrolSpeed;
            patrolAction.patrolRadius = patrolRadius;
            patrolAction.transform = transform;

            var idleAction = new IdleAction();

            patrolSequence.AddChild(patrolAction);
            patrolSequence.AddChild(idleAction);

            root.AddChild(chaseSequence);
            root.AddChild(patrolSequence);

            return root;
        }

        private void OnDrawGizmosSelected()
        {
            if (!showGizmos) return;

            // 绘制检测范围
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);

            // 绘制攻击范围
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);

            // 绘制巡逻范围
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(patrolCenter, patrolRadius);
        }
    }
}
