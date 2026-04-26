using UnityEngine;

namespace BehaviorTree
{
    /// <summary>
    /// 装饰器节点基类
    /// 装饰器节点有且只有一个子节点，用于修改子节点的行为
    /// </summary>
    public abstract class DecoratorNode : Node
    {
        /// <summary>
        /// 获取或设置子节点
        /// </summary>
        public Node Child
        {
            get => children.Count > 0 ? children[0] : null;
            set
            {
                children.Clear();
                if (value != null)
                    AddChild(value);
            }
        }
    }

    /// <summary>
    /// 反转结果装饰器
    /// 成功→失败，失败→成功，Running→Running
    /// </summary>
    public class InverterNode : DecoratorNode
    {
        public override NodeState Execute()
        {
            if (children.Count == 0)
                return NodeState.Failure;

            NodeState childState = children[0].Execute();

            return childState switch
            {
                NodeState.Success => NodeState.Failure,
                NodeState.Failure => NodeState.Success,
                NodeState.Running => NodeState.Running,
                _ => NodeState.Failure
            };
        }
    }

    /// <summary>
    /// 重复执行装饰器
    /// 重复执行子节点 N 次
    /// </summary>
    public class RepeaterNode : DecoratorNode
    {
        private int repeatCount = 3;
        private int currentCount = 0;

        /// <summary>
        /// 重复次数
        /// </summary>
        public int RepeatCount
        {
            get => repeatCount;
            set => repeatCount = Mathf.Max(1, value);
        }

        public override NodeState Execute()
        {
            if (children.Count == 0)
                return NodeState.Failure;

            while (currentCount < repeatCount)
            {
                NodeState childState = children[0].Execute();

                if (childState == NodeState.Running)
                    return NodeState.Running;

                if (childState == NodeState.Failure)
                {
                    currentCount = 0;
                    return NodeState.Failure;
                }

                currentCount++;
            }

            currentCount = 0;
            return NodeState.Success;
        }
    }

    /// <summary>
    /// 一直失败直到成功装饰器
    /// 重复执行直到子节点返回 Success
    /// </summary>
    public class UntilSuccessNode : DecoratorNode
    {
        public override NodeState Execute()
        {
            if (children.Count == 0)
                return NodeState.Failure;

            while (true)
            {
                NodeState childState = children[0].Execute();

                if (childState == NodeState.Success)
                    return NodeState.Success;

                if (childState == NodeState.Running)
                    return NodeState.Running;

                // childState == Failure，继续循环
            }
        }
    }

    /// <summary>
    /// 一直成功直到失败装饰器
    /// 重复执行直到子节点返回 Failure
    /// </summary>
    public class UntilFailNode : DecoratorNode
    {
        public override NodeState Execute()
        {
            if (children.Count == 0)
                return NodeState.Success;

            while (true)
            {
                NodeState childState = children[0].Execute();

                if (childState == NodeState.Failure)
                    return NodeState.Success;

                if (childState == NodeState.Running)
                    return NodeState.Running;

                // childState == Success，继续循环
            }
        }
    }

    /// <summary>
    /// 成功器装饰器
    /// 无论子节点结果如何，都返回 Success
    /// </summary>
    public class SucceederNode : DecoratorNode
    {
        public override NodeState Execute()
        {
            if (children.Count == 0)
                return NodeState.Success;

            children[0].Execute();
            return NodeState.Success;
        }
    }
}
