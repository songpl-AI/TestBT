namespace BehaviorTree
{
    /// <summary>
    /// 总是返回成功的 Action（用于测试）
    /// </summary>
    public class SuccessAction : ActionNode
    {
        protected override NodeState OnExecute()
        {
            return NodeState.Success;
        }
    }

    /// <summary>
    /// 总是返回失败的 Action（用于测试）
    /// </summary>
    public class FailureAction : ActionNode
    {
        protected override NodeState OnExecute()
        {
            return NodeState.Failure;
        }
    }

    /// <summary>
    /// 模拟异步行为的 Action
    /// 前 N-1 次返回 Running，第 N 次返回 Success
    /// </summary>
    public class RunningAction : ActionNode
    {
        private int ticks = 0;
        private int targetTicks = 3;

        protected override NodeState OnExecute()
        {
            ticks++;
            if (ticks >= targetTicks)
            {
                ticks = 0;
                return NodeState.Success;
            }
            return NodeState.Running;
        }
    }
}
