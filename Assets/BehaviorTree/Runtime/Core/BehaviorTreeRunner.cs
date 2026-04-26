using UnityEngine;

namespace BehaviorTree
{
    /// <summary>
    /// 行为树运行器 MonoBehaviour
    /// 挂载到 GameObject 上，每帧驱动行为树执行
    /// </summary>
    public class BehaviorTreeRunner : MonoBehaviour
    {
        /// <summary>
        /// 行为树实例
        /// </summary>
        private BehaviorTree behaviorTree;

        /// <summary>
        /// 根节点（由子类或外部设置）
        /// </summary>
        [SerializeField]
        protected Node treeRoot;

        /// <summary>
        /// 是否启用行为树
        /// </summary>
        [SerializeField]
        protected bool enabled = true;

        protected virtual void Start()
        {
            if (treeRoot != null)
            {
                behaviorTree = new BehaviorTree(treeRoot);
            }
        }

        protected virtual void Update()
        {
            if (!enabled || behaviorTree == null)
                return;

            behaviorTree.Tick();
        }

        /// <summary>
        /// 设置根节点
        /// </summary>
        public void SetRoot(Node root)
        {
            treeRoot = root;
            behaviorTree = new BehaviorTree(root);
        }

        /// <summary>
        /// 获取当前行为树状态
        /// </summary>
        public NodeState GetState()
        {
            return behaviorTree != null ? behaviorTree.GetCurrentState() : NodeState.Failure;
        }
    }
}
