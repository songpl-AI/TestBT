using UnityEngine;
using BehaviorTree.Config;

namespace BehaviorTree
{
    /// <summary>
    /// 配置化行为树验证测试
    /// </summary>
    public class TreeConfigBuildTest : MonoBehaviour
    {
        [Header("测试配置")]
        [SerializeField] private bool runOnStart = true;

        private void Start()
        {
            if (runOnStart)
            {
                RunConfigBuildTest();
            }
        }

        public void RunConfigBuildTest()
        {
            Debug.Log("=== 配置化行为树测试开始 ===");

            TestActionRegistry();
            TestSelectorBuild();
            TestSequenceBuild();

            Debug.Log("=== 配置化行为树测试完成 ===");
        }

        private void TestActionRegistry()
        {
            Debug.Log("\n--- Test: Action 注册机制 ---");

            bool successRegistered = TreeBuilder.IsActionRegistered("SuccessAction");
            bool failureRegistered = TreeBuilder.IsActionRegistered("FailureAction");
            bool runningRegistered = TreeBuilder.IsActionRegistered("RunningAction");
            bool unknownRegistered = TreeBuilder.IsActionRegistered("UnknownAction");

            Debug.Log($"SuccessAction 注册: {successRegistered} (预期: True)");
            Debug.Log($"FailureAction 注册: {failureRegistered} (预期: True)");
            Debug.Log($"RunningAction 注册: {runningRegistered} (预期: True)");
            Debug.Log($"UnknownAction 注册: {unknownRegistered} (预期: False)");
        }

        private void TestSelectorBuild()
        {
            Debug.Log("\n--- Test: Selector 构建 ---");

            var selector = new SelectorNode();
            selector.AddChild(new FailureAction());
            selector.AddChild(new SuccessAction());

            var tree = new BehaviorTree(selector);
            var result = tree.Tick();

            Debug.Log($"Selector [Failure, Success] 结果: {result} (预期: Success)");
        }

        private void TestSequenceBuild()
        {
            Debug.Log("\n--- Test: Sequence 构建 ---");

            var sequence = new SequenceNode();
            sequence.AddChild(new SuccessAction());
            sequence.AddChild(new SuccessAction());

            var tree = new BehaviorTree(sequence);
            var result = tree.Tick();

            Debug.Log($"Sequence [Success, Success] 结果: {result} (预期: Success)");
        }
    }
}
