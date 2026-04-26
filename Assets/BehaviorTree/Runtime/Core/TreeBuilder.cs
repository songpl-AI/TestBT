using System;
using System.Collections.Generic;
using BehaviorTree.Config;
using UnityEngine;

namespace BehaviorTree
{
    /// <summary>
    /// 行为树构建器
    /// 根据 TreeConfig 配置数据构建运行时行为树
    /// </summary>
    public class TreeBuilder
    {
        /// <summary>
        /// 节点ID到实例的映射
        /// </summary>
        private Dictionary<string, Node> nodeMap = new Dictionary<string, Node>();

        /// <summary>
        /// Action 类型注册表
        /// </summary>
        private static Dictionary<string, Func<Node>> actionRegistry = new Dictionary<string, Func<Node>>();

        static TreeBuilder()
        {
            // 注册内置 Action
            RegisterAction("SuccessAction", () => new SuccessAction());
            RegisterAction("FailureAction", () => new FailureAction());
            RegisterAction("RunningAction", () => new RunningAction());

            // 注册内置 Condition
            RegisterAction("SuccessCondition", () => new SuccessCondition());
            RegisterAction("FailureCondition", () => new FailureCondition());
        }

        /// <summary>
        /// 注册 Action 类型
        /// </summary>
        public static void RegisterAction(string typeName, Func<Node> creator)
        {
            actionRegistry[typeName] = creator;
        }

        /// <summary>
        /// 检查 Action 类型是否已注册
        /// </summary>
        public static bool IsActionRegistered(string typeName)
        {
            return actionRegistry.ContainsKey(typeName);
        }

        /// <summary>
        /// 从配置构建行为树
        /// </summary>
        /// <param name="config">树配置</param>
        /// <returns>根节点</returns>
        public Node Build(TreeConfig config)
        {
            if (config == null || config.Nodes == null)
            {
                Debug.LogError("TreeConfig is null or invalid");
                return null;
            }

            nodeMap.Clear();

            // 第一步：创建所有节点实例
            foreach (var nodeData in config.Nodes)
            {
                Node node = CreateNode(nodeData);
                if (node != null)
                {
                    nodeMap[nodeData.id] = node;
                }
            }

            // 第二步：建立父子关系
            foreach (var nodeData in config.Nodes)
            {
                if (!nodeMap.ContainsKey(nodeData.id))
                    continue;

                Node node = nodeMap[nodeData.id];

                foreach (var childId in nodeData.childIds)
                {
                    if (nodeMap.ContainsKey(childId))
                    {
                        node.AddChild(nodeMap[childId]);
                    }
                }
            }

            // 第三步：返回根节点
            if (!string.IsNullOrEmpty(config.RootId) && nodeMap.ContainsKey(config.RootId))
            {
                return nodeMap[config.RootId];
            }

            Debug.LogError("Root node not found in config");
            return null;
        }

        /// <summary>
        /// 根据节点数据创建节点实例
        /// </summary>
        private Node CreateNode(NodeData data)
        {
            Node node = null;

            switch (data.nodeType)
            {
                case NodeType.Sequence:
                    node = new SequenceNode();
                    break;

                case NodeType.Selector:
                    node = new SelectorNode();
                    break;

                case NodeType.Action:
                    node = CreateActionNode(data);
                    break;

                case NodeType.Condition:
                    node = CreateActionNode(data);
                    break;

                case NodeType.Inverter:
                    node = new InverterNode();
                    break;

                case NodeType.Repeater:
                    node = new RepeaterNode();
                    break;

                case NodeType.UntilSuccess:
                    node = new UntilSuccessNode();
                    break;

                case NodeType.UntilFail:
                    node = new UntilFailNode();
                    break;

                default:
                    Debug.LogWarning($"Unknown node type: {data.nodeType}");
                    break;
            }

            return node;
        }

        /// <summary>
        /// 创建行为节点
        /// </summary>
        private Node CreateActionNode(NodeData data)
        {
            string actionType = data.actionType;

            if (string.IsNullOrEmpty(actionType))
            {
                Debug.LogWarning($"Action node '{data.id}' has no actionType, defaulting to SuccessAction");
                return new SuccessAction();
            }

            if (actionRegistry.TryGetValue(actionType, out var creator))
            {
                return creator();
            }

            Debug.LogWarning($"Unknown action type: '{actionType}', defaulting to SuccessAction");
            return new SuccessAction();
        }
    }
}
