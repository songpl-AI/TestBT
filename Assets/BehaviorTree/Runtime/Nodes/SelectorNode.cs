namespace BehaviorTree
{
    /// <summary>
    /// 选择组合节点
    /// 从左到右依次尝试子节点，返回第一个成功的
    /// - 遇到成功：立即返回Success
    /// - 遇到运行中：立即返回Running
    /// - 全部失败：返回Failure
    /// </summary>
    public class SelectorNode : Node
    {
        /// <summary>
        /// 当前正在尝试的子节点索引
        /// </summary>
        private int currentChildIndex = 0;

        /// <summary>
        /// 执行选择节点的逻辑
        /// </summary>
        /// <returns>节点执行状态</returns>
        public override NodeState Execute()
        {
            // 遍历所有子节点
            while (currentChildIndex < children.Count)
            {
                Node child = children[currentChildIndex];
                NodeState childState = child.Execute();

                // 子节点成功，找到一个可行的
                if (childState == NodeState.Success)
                {
                    currentChildIndex = 0; // 重置索引
                    return NodeState.Success;
                }

                // 子节点还在运行，需要继续
                if (childState == NodeState.Running)
                {
                    return NodeState.Running;
                }

                // 子节点失败，尝试下一个子节点
                currentChildIndex++;
            }

            // 所有子节点都执行失败
            currentChildIndex = 0; // 重置索引，为下次执行准备
            return NodeState.Failure;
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
