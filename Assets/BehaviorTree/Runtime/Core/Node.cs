using System.Collections.Generic;

namespace BehaviorTree
{
    /// <summary>
    /// 行为树节点基类
    /// </summary>
    public abstract class Node
    {
        /// <summary>
        /// 子节点列表
        /// </summary>
        protected List<Node> children = new List<Node>();

        /// <summary>
        /// 获取或设置父节点
        /// </summary>
        public Node Parent { get; set; }

        /// <summary>
        /// 执行节点逻辑
        /// </summary>
        /// <returns>节点执行状态</returns>
        public abstract NodeState Execute();

        /// <summary>
        /// 添加子节点
        /// </summary>
        public void AddChild(Node child)
        {
            child.Parent = this;
            children.Add(child);
        }

        /// <summary>
        /// 移除子节点
        /// </summary>
        public void RemoveChild(Node child)
        {
            children.Remove(child);
        }

        /// <summary>
        /// 清空子节点
        /// </summary>
        public void ClearChildren()
        {
            children.Clear();
        }
    }
}
