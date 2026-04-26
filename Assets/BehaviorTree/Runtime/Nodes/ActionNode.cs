namespace BehaviorTree
{
    /// <summary>
    /// 行为节点基类
    /// 执行具体游戏逻辑
    /// </summary>
    public abstract class ActionNode : Node
    {
        /// <summary>
        /// 执行行为逻辑（子类实现）
        /// </summary>
        /// <returns>执行结果</returns>
        protected virtual NodeState OnExecute()
        {
            return NodeState.Success;
        }

        /// <summary>
        /// 执行行为逻辑
        /// </summary>
        /// <returns>执行结果</returns>
        public override NodeState Execute()
        {
            return OnExecute();
        }
    }
}
