namespace BehaviorTree
{
    /// <summary>
    /// 行为树运行时
    /// 持有根节点，每帧Tick执行
    /// </summary>
    public class BehaviorTree
    {
        /// <summary>
        /// 根节点
        /// </summary>
        private Node rootNode;

        /// <summary>
        /// 当前树的状态
        /// </summary>
        private NodeState currentState;

        public BehaviorTree(Node root)
        {
            rootNode = root;
        }

        /// <summary>
        /// 每帧调用，执行行为树
        /// </summary>
        /// <returns>根节点的执行状态</returns>
        public NodeState Tick()
        {
            if (rootNode == null)
                return NodeState.Failure;

            currentState = rootNode.Execute();
            return currentState;
        }

        /// <summary>
        /// 获取当前状态
        /// </summary>
        public NodeState GetCurrentState()
        {
            return currentState;
        }

        /// <summary>
        /// 中断行为树执行
        /// </summary>
        public void Abort()
        {
            currentState = NodeState.Failure;
        }
    }
}
