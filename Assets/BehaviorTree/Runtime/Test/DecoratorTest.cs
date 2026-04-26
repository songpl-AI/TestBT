using UnityEngine;

namespace BehaviorTree
{
    /// <summary>
    /// 装饰器节点测试
    /// </summary>
    public class DecoratorTest : MonoBehaviour
    {
        [Header("测试配置")]
        [SerializeField] private bool runOnStart = true;

        private void Start()
        {
            if (runOnStart)
            {
                RunTests();
            }
        }

        public void RunTests()
        {
            Debug.Log("=== 装饰器节点测试开始 ===");

            TestInverter();
            TestRepeater();
            TestUntilSuccess();
            TestUntilFail();

            Debug.Log("=== 装饰器节点测试完成 ===");
        }

        #region Inverter 测试

        private void TestInverter()
        {
            Debug.Log("\n--- Test: Inverter 反转器 ---");

            // Test: Inverter + FailureAction → Success
            var inverter1 = new InverterNode();
            inverter1.Child = new FailureAction();
            var tree1 = new BehaviorTree(inverter1);
            var result1 = tree1.Tick();
            Debug.Log($"Inverter[FailureAction] = {result1} (预期: Success)");
            LogResult("Inverter[Failure→Success]", result1 == NodeState.Success);

            // Test: Inverter + SuccessAction → Failure
            var inverter2 = new InverterNode();
            inverter2.Child = new SuccessAction();
            var tree2 = new BehaviorTree(inverter2);
            var result2 = tree2.Tick();
            Debug.Log($"Inverter[SuccessAction] = {result2} (预期: Failure)");
            LogResult("Inverter[Success→Failure]", result2 == NodeState.Failure);

            // Test: Inverter + RunningAction → Running
            var inverter3 = new InverterNode();
            inverter3.Child = new RunningAction();
            var tree3 = new BehaviorTree(inverter3);
            var r3 = tree3.Tick();
            Debug.Log($"Inverter[RunningAction] = {r3} (预期: Running)");
            LogResult("Inverter[Running→Running]", r3 == NodeState.Running);
        }

        #endregion

        #region Repeater 测试

        private void TestRepeater()
        {
            Debug.Log("\n--- Test: Repeater 重复器 ---");

            // Test: Repeater(3) + SuccessAction → 3次后Success
            var repeater = new RepeaterNode();
            repeater.RepeatCount = 3;
            repeater.Child = new SuccessAction();
            var tree = new BehaviorTree(repeater);

            var result = tree.Tick();
            Debug.Log($"Repeater(3)[SuccessAction] = {result} (预期: Success)");
            LogResult("Repeater 3次后成功", result == NodeState.Success);

            // Test: Repeater(2) + FailureAction → Failure
            var repeater2 = new RepeaterNode();
            repeater2.RepeatCount = 2;
            repeater2.Child = new FailureAction();
            var tree2 = new BehaviorTree(repeater2);

            var result2 = tree2.Tick();
            Debug.Log($"Repeater(2)[FailureAction] = {result2} (预期: Failure)");
            LogResult("Repeater 遇到Failure", result2 == NodeState.Failure);
        }

        #endregion

        #region UntilSuccess 测试

        private void TestUntilSuccess()
        {
            Debug.Log("\n--- Test: UntilSuccess 直到成功 ---");

            // Test: UntilSuccess + FailureAction → 重复直到Success
            // 创建特殊的Action：前2次Failure，第3次Success
            var untilSuccess = new UntilSuccessNode();
            untilSuccess.Child = new ConditionalAction(
                () => NodeState.Failure,
                () => NodeState.Failure,
                () => NodeState.Success
            );

            var tree = new BehaviorTree(untilSuccess);
            var result = tree.Tick();
            Debug.Log($"UntilSuccess[3次后Success] = {result} (预期: Success)");
            LogResult("UntilSuccess 直到成功", result == NodeState.Success);

            // Test: UntilSuccess + SuccessAction → 第一次就Success
            var untilSuccess2 = new UntilSuccessNode();
            untilSuccess2.Child = new SuccessAction();
            var tree2 = new BehaviorTree(untilSuccess2);
            var result2 = tree2.Tick();
            Debug.Log($"UntilSuccess[SuccessAction] = {result2} (预期: Success)");
            LogResult("UntilSuccess[Success]", result2 == NodeState.Success);
        }

        #endregion

        #region UntilFail 测试

        private void TestUntilFail()
        {
            Debug.Log("\n--- Test: UntilFail 直到失败 ---");

            // Test: UntilFail + SuccessAction → 重复直到Failure
            // 创建特殊的Action：前2次Success，第3次Failure
            var untilFail = new UntilFailNode();
            untilFail.Child = new ConditionalAction(
                () => NodeState.Success,
                () => NodeState.Success,
                () => NodeState.Failure
            );

            var tree = new BehaviorTree(untilFail);
            var result = tree.Tick();
            Debug.Log($"UntilFail[3次后Fail] = {result} (预期: Success)");
            LogResult("UntilFail 直到失败后返回Success", result == NodeState.Success);

            // Test: UntilFail + FailureAction → 第一次就Failure但返回Success
            var untilFail2 = new UntilFailNode();
            untilFail2.Child = new FailureAction();
            var tree2 = new BehaviorTree(untilFail2);
            var result2 = tree2.Tick();
            Debug.Log($"UntilFail[FailureAction] = {result2} (预期: Success)");
            LogResult("UntilFail[Failure→Success]", result2 == NodeState.Success);
        }

        #endregion

        private void LogResult(string testName, bool passed)
        {
            if (passed)
                Debug.Log($"  ✓ {testName}");
            else
                Debug.LogError($"  ✗ {testName}");
        }
    }

    /// <summary>
    /// 条件Action：按顺序返回预设的结果
    /// </summary>
    public class ConditionalAction : ActionNode
    {
        private System.Func<NodeState>[] states;
        private int index = 0;

        public ConditionalAction(params System.Func<NodeState>[] states)
        {
            this.states = states;
        }

        protected override NodeState OnExecute()
        {
            if (index >= states.Length)
                index = states.Length - 1;

            return states[index++]();
        }
    }
}
