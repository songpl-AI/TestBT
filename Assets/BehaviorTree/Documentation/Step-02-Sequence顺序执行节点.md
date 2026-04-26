# Step 02: Sequence 顺序执行节点

## 目标
实现组合节点中的 Sequence（顺序执行）节点。

## Sequence 节点语义

**核心思想：** "全部成功才算成功"

```
Sequence
├── CheckConditions()   → Success
├── DoActionA()        → Success
└── DoActionB()        → Success
    ↓
整个 Sequence 返回 Success
```

**执行逻辑：**
```
for each child (from left to right):
    result = child.Execute()

    if result == Failure:
        return Failure  // 遇到失败，立即停止

    if result == Running:
        return Running   // 遇到运行中，下次继续从这里执行

    // result == Success，继续下一个子节点

return Success  // 所有子节点都成功
```

## 为什么这样设计？

### 场景举例：巡逻敌人AI

```
敌人巡逻 Sequence:
├── Check: 前方是否有障碍物？     → Success (没有)
├── Action: 向前移动一步          → Success (移动成功)
├── Action: 播放脚步声            → Success (播放成功)
└── Check: 是否到达巡逻点？       → Failure (还没到)

结果: Failure → 触发后续逻辑（如改变巡逻方向）
```

### Running 状态的重要性

假设"向前移动一步"需要多帧完成：

```
第一帧:
    child[0].Execute() → Success (检查通过)
    child[1].Execute() → Running (移动中...)
    return Running

第二帧（继续执行）:
    child[1].Execute() → Running (还在移动)
    return Running

第三帧:
    child[1].Execute() → Success (移动完成)
    child[2].Execute() → Success (播放音效)
    child[3].Execute() → Success (到达巡逻点)
    return Success
```

**关键点：** `currentChildIndex` 记住了执行到哪个子节点，下次调用从断点继续。

## 代码设计

### 成员变量

```csharp
private int currentChildIndex = 0;
```

- 记录当前执行到哪个子节点
- Running 时保存位置，Success/Failure 后重置

### 执行流程

```
Execute():
    while currentChildIndex < children.Count:
        child = children[currentChildIndex]
        state = child.Execute()

        if state == Failure:
            reset()
            return Failure

        if state == Running:
            return Running

        currentChildIndex++

    reset()
    return Success
```

## 为什么 while 而不是 for？

```csharp
// while 循环的好处：
while (currentChildIndex < children.Count)
{
    Node child = children[currentChildIndex];
    NodeState childState = child.Execute();

    if (childState == NodeState.Running)
        return NodeState.Running;

    currentChildIndex++;
}
```

**理由：**
- 在循环内部可能 `return Running`
- 循环体内有多个 `return` 出口
- `for` 循环的第三个表达式不容易与这些 `return` 配合

## 注意事项

1. **每次执行完毕要重置索引**
   - 否则下次从头开始会丢失位置
   - 只有完整执行完所有子节点才重置

2. **子节点顺序很重要**
   - Sequence 按添加顺序执行
   - 先放检查条件，再放执行动作

## 验证方式

创建测试用 Sequence：
```
Sequence
├── Action: 返回 Success
├── Action: 返回 Failure  (这会导致整个 Sequence 失败)
└── Action: 返回 Success
```

调用两次 Execute，预期：
1. 第一次执行到 child[1] 返回 Failure
2. 后续执行从 child[0] 重新开始

## 下一步
实现 Selector（选择）组合节点。
