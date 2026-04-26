# Step 11: Condition 条件节点

## 什么是 Condition？

Condition（条件节点）用于**检查条件是否满足**，不执行具体行为。

| 对比 | Action | Condition |
|------|--------|-----------|
| **用途** | 执行具体行为（移动、攻击） | 检查条件（是否有敌人） |
| **返回** | Success / Failure / Running | Success / Failure |
| **典型场景** | 移动、攻击、播放动画 | 血量检查、距离检查、状态检查 |

## 设计说明

Condition 底层与 Action 完全相同，区别仅在语义：

```csharp
// Action 和 Condition 共用同一套注册表
// 只是配置时使用不同的 NodeType
```

## 已注册的 Condition 类型

| 类型名 | 说明 |
|--------|------|
| `SuccessCondition` | 条件永远成功 |
| `FailureCondition` | 条件永远失败 |

## 使用方式

在 TreeConfig 中配置：

```
Nodes:
  - id: "hasEnemy"
    nodeType: Condition      ← 使用 Condition 类型
    actionType: SuccessCondition
```

## 实际应用示例

### 敌人AI行为树

```
Selector
├── Sequence (攻击逻辑)
│   ├── Condition: 敌人是否在视野？     → Success / Failure
│   └── Action: 执行攻击              → Success / Running
└── Sequence (巡逻逻辑)
    ├── Condition: 是否到达巡逻点？     → Success / Failure
    └── Action: 移动到巡逻点           → Success / Running
```

### 巡逻逻辑

```
Sequence
├── Condition: 血量是否高于30%？      → Success (继续巡逻)
├── Condition: 是否有敌人接近？        → Failure (停止巡逻)
└── Action: 巡逻                      → Success / Running
```

## 为什么需要 Condition？

1. **语义清晰** — 代码中一眼看出是"检查"还是"执行"
2. **编辑器友好** — 可视化时可以给 Condition 不同的图标
3. **便于优化** — 条件检查可以批量预计算

## 下一步
可选：添加更多节点类型（Decorator 等）
