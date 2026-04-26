namespace BehaviorTree
{
    /// <summary>
    /// 节点执行状态
    /// </summary>
    public enum NodeState
    {
        /// <summary>成功</summary>
        Success,
        /// <summary>失败</summary>
        Failure,
        /// <summary>运行中（需要继续执行）</summary>
        Running
    }
}
