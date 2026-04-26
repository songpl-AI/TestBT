namespace BehaviorTree
{
    /// <summary>
    /// 条件节点基类
    /// 与 ActionNode 结构相同，区别在于语义（用于条件检查）
    /// </summary>
    public abstract class ConditionNode : ActionNode
    {
        // 直接复用 ActionNode 的执行机制
        // 子类覆写 OnExecute() 返回 Success 或 Failure
    }

    /// <summary>
    /// 总是成功的条件（用于测试）
    /// </summary>
    public class SuccessCondition : ConditionNode
    {
        protected override NodeState OnExecute()
        {
            return NodeState.Success;
        }
    }

    /// <summary>
    /// 总是失败的条件（用于测试）
    /// </summary>
    public class FailureCondition : ConditionNode
    {
        protected override NodeState OnExecute()
        {
            return NodeState.Failure;
        }
    }
}
