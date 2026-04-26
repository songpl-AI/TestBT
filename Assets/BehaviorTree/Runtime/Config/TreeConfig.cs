using UnityEngine;

namespace BehaviorTree.Config
{
    /// <summary>
    /// 行为树配置 Asset
    /// 创建方式：Assets > Create > BehaviorTree > Tree Config
    /// </summary>
    [CreateAssetMenu(fileName = "NewTreeConfig", menuName = "BehaviorTree/Tree Config")]
    public class TreeConfig : ScriptableObject
    {
        /// <summary>
        /// 根节点ID
        /// </summary>
        [Tooltip("根节点的ID")]
        public string rootId = "root";

        /// <summary>
        /// 所有节点数据
        /// </summary>
        [Tooltip("行为树中的所有节点")]
        public NodeDataList nodes = new NodeDataList();

        /// <summary>
        /// 获取根节点ID
        /// </summary>
        public string RootId => rootId;

        /// <summary>
        /// 获取所有节点
        /// </summary>
        public System.Collections.Generic.List<NodeData> Nodes => nodes.list;

        /// <summary>
        /// 根据ID查找节点
        /// </summary>
        public NodeData GetNode(string id)
        {
            return nodes.list.Find(n => n.id == id);
        }
    }

    /// <summary>
    /// 节点列表包装器（用于Unity序列化）
    /// </summary>
    [System.Serializable]
    public class NodeDataList
    {
        public System.Collections.Generic.List<NodeData> list = new System.Collections.Generic.List<NodeData>();
    }
}
