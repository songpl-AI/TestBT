using System;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorTree.Config
{
    /// <summary>
    /// 节点类型枚举
    /// </summary>
    public enum NodeType
    {
        /// <summary>顺序执行节点</summary>
        Sequence,

        /// <summary>选择执行节点</summary>
        Selector,

        /// <summary>行为节点</summary>
        Action,

        /// <summary>条件节点</summary>
        Condition,

        /// <summary>反转装饰器</summary>
        Inverter,

        /// <summary>重复装饰器</summary>
        Repeater,

        /// <summary>直到成功装饰器</summary>
        UntilSuccess,

        /// <summary>直到失败装饰器</summary>
        UntilFail,
    }

    /// <summary>
    /// 节点配置数据
    /// 用于在 ScriptableObject 中存储节点信息
    /// </summary>
    [Serializable]
    public class NodeData
    {
        /// <summary>
        /// 节点唯一标识
        /// </summary>
        public string id;

        /// <summary>
        /// 节点类型
        /// </summary>
        public NodeType nodeType;

        /// <summary>
        /// 节点名称（用于显示）
        /// </summary>
        public string name;

        /// <summary>
        /// 行为类型（Action/Condition节点使用）
        /// 例如: "SuccessAction", "FailureAction", "MoveToTargetAction"
        /// </summary>
        public string actionType = "";

        /// <summary>
        /// 参数字符串（JSON格式，传递给节点）
        /// </summary>
        [TextArea]
        public string parameters = "{}";

        /// <summary>
        /// 子节点ID列表（顺序对应）
        /// </summary>
        public List<string> childIds = new List<string>();
    }

    /// <summary>
    /// 行为树配置数据
    /// </summary>
    [Serializable]
    public class TreeConfigData
    {
        /// <summary>
        /// 根节点ID
        /// </summary>
        public string rootId;

        /// <summary>
        /// 所有节点数据
        /// </summary>
        public List<NodeData> nodes = new List<NodeData>();

        /// <summary>
        /// 根据ID查找节点
        /// </summary>
        public NodeData FindNode(string id)
        {
            return nodes.Find(n => n.id == id);
        }
    }
}
