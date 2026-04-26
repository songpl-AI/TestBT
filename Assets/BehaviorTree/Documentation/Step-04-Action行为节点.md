# Step 04: Action 行为节点

## 目标
实现 Action 行为节点基类，以及用于测试的示例 Action 类。

## Action 节点语义

**核心思想：** 行为树的"叶子节点"，执行具体游戏逻辑

```
BehaviorTree
└── Sequence
    ├── Selector
    │   ├── Action: 检查敌人是否在视野
    │   └── Action: 巡逻
    ├── Action: 移动到敌人位置
    └── Action: 攻击
```

Action 节点特点：
- **没有子节点**（叶子节点）
- 执行具体行为（移动、攻击、检查条件等）
- 返回 Success / Failure / Running

## 代码设计

```csharp
public abstract class ActionNode : Node
{
    // Action 节点不需要子节点管理

    // 子类实现核心逻辑
    protected abstract NodeState Execute();

    // 覆写基类方法，直接调用子类实现
    public override NodeState Execute()
    {
        return Execute();
    }
}
```

### 为什么覆写 Execute()？

```
Node.Execute()        → 遍历子节点
ActionNode.Execute()  → 直接执行行为
```

基类的 `Execute()` 是遍历 children 列表，但 Action 是叶子节点，没有子节点。所以 ActionNode 覆写了这个方法，直接执行自己的逻辑。

## 测试用 Action 类

为了验证行为树，我们需要几个简单的测试 Action：

```csharp
/// <summary>
/// 总是返回成功的 Action
/// </summary>
public class SuccessAction : ActionNode
{
    protected override NodeState Execute() => NodeState.Success;
}

/// <summary>
/// 总是返回失败的 Action
/// </summary>
public class FailureAction : ActionNode
{
    protected override NodeState Execute() => NodeState.Failure;
}

/// <summary>
/// 总是返回 Running 的 Action（用于测试异步行为）
/// </summary>
public class RunningAction : ActionNode
{
    private int ticks = 0;

    protected override NodeState Execute()
    {
        ticks++;
        if (ticks >= 3)
        {
            ticks = 0;
            return NodeState.Success;
        }
        return NodeState.Running;
    }
}
```

## 验证方式

### 测试 1：Sequence 基本流程

```csharp
var sequence = new SequenceNode();
sequence.AddChild(new SuccessAction());
sequence.AddChild(new SuccessAction());
sequence.AddChild(new SuccessAction());

// 执行3次
sequence.Execute();  // → Success
sequence.Execute();  // → Success
sequence.Execute();  // → Success
```

预期：全部返回 Success

### 测试 2：Sequence 遇到 Failure

```csharp
var sequence = new SequenceNode();
sequence.AddChild(new SuccessAction());
sequence.AddChild(new FailureAction());
sequence.AddChild(new SuccessAction()); // 不会执行

// 第一次
sequence.Execute();  // → Failure (停在 FailureAction)

// 重置后第二次
sequence.Execute();  // → Failure (还是停在 FailureAction)
```

### 测试 3：Selector 基本流程

```csharp
var selector = new SelectorNode();
selector.AddChild(new FailureAction());
selector.AddChild(new SuccessAction());
selector.AddChild(new SuccessAction()); // 不会执行

selector.Execute();  // → Success (停在 SuccessAction)
```

### 测试 4：Running 状态

```csharp
var runningAction = new RunningAction();

runningAction.Execute();  // → Running (ticks=1)
runningAction.Execute();  // → Running (ticks=2)
runningAction.Execute();  // → Success  (ticks=3, 重置)
runningAction.Execute();  // → Running (ticks=1)
```

## 下一步
Phase 1 核心节点已完成。接下来实现 **Phase 2: 运行时核心 (BehaviorTree Runner)**。
