namespace BehaviorTree
{
    /// <summary>
    /// 顺序执行组合节点
    /// 从左到右依次执行子节点
    /// - 遇到失败：立即返回Failure
    /// - 遇到运行中：立即返回Running
    /// - 全部成功：返回Success
    /// </summary>
    public class SequenceNode : Node
    {
        /// <summary>
        /// 当前正在执行的子节点索引
        /// </summary>
        private int currentChildIndex = 0;

        /// <summary>
        /// 执行顺序节点的逻辑
        /// </summary>
        /// <returns>节点执行状态</returns>
        public override NodeState Execute()
        {
            // 遍历所有子节点
            while (currentChildIndex < children.Count)
            {
                Node child = children[currentChildIndex];
                NodeState childState = child.Execute();

                // 子节点失败，整个序列失败
                if (childState == NodeState.Failure)
                {
                    currentChildIndex = 0; // 重置索引
                    return NodeState.Failure;
                }

                // 子节点还在运行，需要继续
                if (childState == NodeState.Running)
                {
                    return NodeState.Running;
                }

                // 子节点成功，继续下一个子节点
                currentChildIndex++;
            }

            // 所有子节点都执行成功
            currentChildIndex = 0; // 重置索引，为下次执行准备
            return NodeState.Success;
        }

        /// <summary>
        /// 重置节点状态
        /// </summary>
        public void Reset()
        {
            currentChildIndex = 0;
        }
    }
}
