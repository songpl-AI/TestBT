using UnityEngine;
using BehaviorTree.Config;

namespace BehaviorTree
{
    /// <summary>
    /// 配置化行为树运行时测试
    /// </summary>
    public class ConfigTreeTest : MonoBehaviour
    {
        [Header("配置")]
        [SerializeField] private TreeConfig treeConfig;

        [Header("设置")]
        [SerializeField] private bool runOnce = true;

        private BehaviorTree behaviorTree;
        private TreeBuilder builder = new TreeBuilder();

        void Start()
        {
            if (treeConfig == null)
            {
                Debug.LogError("TreeConfig 未设置！");
                return;
            }

            Debug.Log($"加载 TreeConfig: {treeConfig.name}");
            LogConfig(treeConfig);

            Node root = builder.Build(treeConfig);
            if (root == null)
            {
                Debug.LogError("构建行为树失败！");
                return;
            }

            behaviorTree = new BehaviorTree(root);
            Debug.Log("行为树构建成功！");

            if (runOnce)
            {
                NodeState result = behaviorTree.Tick();
                Debug.Log($"执行结果: {result}");
            }
        }

        void Update()
        {
            if (!runOnce && behaviorTree != null)
            {
                behaviorTree.Tick();
            }
        }

        private void LogConfig(TreeConfig config)
        {
            Debug.Log($"  Root Id: {config.RootId}");
            Debug.Log($"  Nodes count: {config.Nodes.Count}");

            foreach (var node in config.Nodes)
            {
                Debug.Log($"    - [{node.id}] {node.nodeType} | {node.name} | actionType: {node.actionType}");
                if (node.childIds.Count > 0)
                {
                    Debug.Log($"      children: {string.Join(", ", node.childIds)}");
                }
            }
        }
    }
}
