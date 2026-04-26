# Step 03: Selector 选择节点

## 目标
实现组合节点中的 Selector（选择）节点。

## Selector 节点语义

**核心思想：** "有一个成功就算成功"

```
Selector
├── Action: 尝试攻击     → Failure (敌人不在范围)
├── Action: 尝试移动     → Success  (移动成功!)
└── Action: 原地等待     → (不执行)

结果: Success → 不需要执行后续选项
```

**执行逻辑：**
```
for each child (from left to right):
    result = child.Execute()

    if result == Success:
        return Success  // 找到一个成功的，立即停止

    if result == Running:
        return Running   // 遇到运行中，下次继续从这里尝试

    // result == Failure，继续下一个子节点

return Failure  // 所有子节点都失败了
```

## Sequence vs Selector 对比

| 特性 | Sequence | Selector |
|------|----------|----------|
| **成功条件** | 全部成功 | 有一个成功 |
| **失败条件** | 有一个失败 | 全部失败 |
| **编程中的类比** | AND (&&) | OR (\|\|) |
| **失败时的行为** | 立即停止 | 尝试下一个 |

### 对比图示

```
Sequence:                    Selector:
[A]→[B]→[C]                 [A]→[B]→[C]
 │    │    │                 │    │    │
 ↓    ↓    ↓                 ↓    ↓    ↓
Success Success             Failure Success
 │    │    │                 ╳    │    │
 ↓    ↓    ↓                 ↓    ↓    ↓
Success (全部通过)          Success (找到即停)
```

## 为什么这样设计？

### 场景举例：敌人AI攻击选择

```
Selector (尝试攻击敌人)
├── Check: 敌人是否在近战范围？  → Failure (太远)
├── Check: 敌人是否在远程范围？  → Success  (在远程)
│   └── 执行远程攻击
└── Action: 移动接近敌人       → (不执行)

结果: Success (远程攻击)
```

### 另一个场景：逃跑决策

```
Selector (生存优先)
├── Check: 血量是否高于30%？   → Success (还很健康)
│   └── 继续巡逻
├── Action: 逃跑             → (不执行)
└── Action: 原地死亡         → (不执行)

结果: Success (不需要逃跑)
```

## Running 状态的处理

与 Sequence 相同：
- 记录 `currentChildIndex` 保存断点
- 再次调用时从断点继续尝试下一个子节点

```
第一帧:
    child[0].Execute() → Failure (条件不满足)
    child[1].Execute() → Running (移动中...)
    return Running

第二帧（继续尝试）:
    child[1].Execute() → Running (还在移动)
    return Running

第三帧:
    child[1].Execute() → Success (到达目的地)
    return Success
```

## 代码对比：Sequence vs Selector

```csharp
// Sequence: 遇到Failure停止
public override NodeState Execute()
{
    while (currentChildIndex < children.Count)
    {
        var state = children[currentChildIndex].Execute();

        if (state == NodeState.Failure)
            return NodeState.Failure;  // ← 失败就停

        if (state == NodeState.Running)
            return NodeState.Running;

        currentChildIndex++;
    }
    return NodeState.Success;
}

// Selector: 遇到Success停止
public override NodeState Execute()
{
    while (currentChildIndex < children.Count)
    {
        var state = children[currentChildIndex].Execute();

        if (state == NodeState.Success)
            return NodeState.Success;  // ← 成功就停

        if (state == NodeState.Running)
            return NodeState.Running;

        currentChildIndex++;
    }
    return NodeState.Failure;
}
```

**关键差异：**
- Sequence: `Failure` 时停止
- Selector: `Success` 时停止

## 验证方式

创建测试用 Selector：
```
Selector
├── Action_A: 返回 Failure
├── Action_B: 返回 Success
└── Action_C: 返回 Success
```

预期：返回 Action_B 的结果 Success，不会执行 Action_C。

## 下一步
实现 Action 行为节点基类。
