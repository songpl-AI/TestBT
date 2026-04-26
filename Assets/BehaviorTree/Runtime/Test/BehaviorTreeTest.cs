using UnityEngine;

namespace BehaviorTree
{
    /// <summary>
    /// 行为树验证测试
    /// 运行方式：Play时挂载到任意GameObject
    /// </summary>
    public class BehaviorTreeTest : MonoBehaviour
    {
        [Header("测试配置")]
        [SerializeField] private bool runOnStart = true;
        [SerializeField] private int testCase = 0;

        private void Start()
        {
            if (runOnStart)
            {
                RunTests();
            }
        }

        public void RunTests()
        {
            Debug.Log("=== 行为树测试开始 ===");

            TestSequenceAllSuccess();
            TestSequenceWithFailure();
            TestSequenceWithRunning();
            TestSelectorAllFailure();
            TestSelectorWithSuccess();
            TestSelectorWithRunning();
            TestComplexTree();

            Debug.Log("=== 行为树测试完成 ===");
        }

        #region Sequence 测试

        private void TestSequenceAllSuccess()
        {
            Debug.Log("\n--- Test: Sequence 全部成功 ---");

            var sequence = new SequenceNode();
            sequence.AddChild(new SuccessAction());
            sequence.AddChild(new SuccessAction());
            sequence.AddChild(new SuccessAction());

            var tree = new BehaviorTree(sequence);
            var result = tree.Tick();

            LogResult("全部Success", result, NodeState.Success);
        }

        private void TestSequenceWithFailure()
        {
            Debug.Log("\n--- Test: Sequence 遇到 Failure ---");

            var sequence = new SequenceNode();
            sequence.AddChild(new SuccessAction());
            sequence.AddChild(new FailureAction());
            sequence.AddChild(new SuccessAction()); // 不会执行

            var tree = new BehaviorTree(sequence);
            var result = tree.Tick();

            LogResult("停在FailureAction", result, NodeState.Failure);

            // 第二次调用，应该还是从第一个开始
            result = tree.Tick();
            LogResult("第二次调用", result, NodeState.Failure);
        }

        private void TestSequenceWithRunning()
        {
            Debug.Log("\n--- Test: Sequence 遇到 Running ---");

            var sequence = new SequenceNode();
            sequence.AddChild(new SuccessAction());
            sequence.AddChild(new RunningAction()); // 3次后成功
            sequence.AddChild(new SuccessAction());

            var tree = new BehaviorTree(sequence);

            // 第1次：停在 RunningAction
            var result = tree.Tick();
            LogResult("第1次 Tick", result, NodeState.Running);

            // 第2次：继续 RunningAction
            result = tree.Tick();
            LogResult("第2次 Tick", result, NodeState.Running);

            // 第3次：RunningAction 成功，继续执行到最后的 SuccessAction
            result = tree.Tick();
            LogResult("第3次 Tick (完成)", result, NodeState.Success);
        }

        #endregion

        #region Selector 测试

        private void TestSelectorAllFailure()
        {
            Debug.Log("\n--- Test: Selector 全部 Failure ---");

            var selector = new SelectorNode();
            selector.AddChild(new FailureAction());
            selector.AddChild(new FailureAction());
            selector.AddChild(new FailureAction());

            var tree = new BehaviorTree(selector);
            var result = tree.Tick();

            LogResult("全部Failure", result, NodeState.Failure);
        }

        private void TestSelectorWithSuccess()
        {
            Debug.Log("\n--- Test: Selector 遇到 Success ---");

            var selector = new SelectorNode();
            selector.AddChild(new FailureAction());
            selector.AddChild(new SuccessAction());
            selector.AddChild(new SuccessAction()); // 不会执行

            var tree = new BehaviorTree(selector);
            var result = tree.Tick();

            LogResult("停在SuccessAction", result, NodeState.Success);
        }

        private void TestSelectorWithRunning()
        {
            Debug.Log("\n--- Test: Selector 遇到 Running ---");

            var selector = new SelectorNode();
            selector.AddChild(new FailureAction());
            selector.AddChild(new RunningAction()); // 3次后成功
            selector.AddChild(new SuccessAction()); // 不会执行

            var tree = new BehaviorTree(selector);

            // 第1次
            var result = tree.Tick();
            LogResult("第1次 Tick", result, NodeState.Running);

            // 第2次
            result = tree.Tick();
            LogResult("第2次 Tick", result, NodeState.Running);

            // 第3次：RunningAction 成功
            result = tree.Tick();
            LogResult("第3次 Tick (完成)", result, NodeState.Success);
        }

        #endregion

        #region 复杂树测试

        private void TestComplexTree()
        {
            Debug.Log("\n--- Test: 复杂树结构 ---");

            // 构造复杂树：
            // Selector
            // ├── Sequence
            // │   ├── Action: Failure
            // │   └── Action: Success (不会执行)
            // └── Sequence
            //     ├── Action: Success
            //     └── Action: Success

            var complexTree = new SelectorNode();

            var seq1 = new SequenceNode();
            seq1.AddChild(new FailureAction());
            seq1.AddChild(new SuccessAction()); // 不会执行

            var seq2 = new SequenceNode();
            seq2.AddChild(new SuccessAction());
            seq2.AddChild(new SuccessAction());

            complexTree.AddChild(seq1);
            complexTree.AddChild(seq2);

            var tree = new BehaviorTree(complexTree);
            var result = tree.Tick();

            // seq1[0] Failure → seq1失败 → seq2 执行 → seq2 全部Success
            LogResult("复杂树结果", result, NodeState.Success);
        }

        #endregion

        private void LogResult(string testName, NodeState actual, NodeState expected)
        {
            if (actual == expected)
            {
                Debug.Log($"✓ {testName}: {actual} (预期: {expected})");
            }
            else
            {
                Debug.LogError($"✗ {testName}: {actual} (预期: {expected})");
            }
        }
    }
}
