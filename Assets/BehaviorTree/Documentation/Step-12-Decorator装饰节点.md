# Step 12: Decorator 装饰节点

## 什么是 Decorator？

装饰器节点是一种**修改子节点行为**的节点，与组合节点（Sequence/Selector）不同：
- 组合节点：管理**多个**子节点
- 装饰器节点：修改**单个**子节点的行为

## 装饰器类型

| 装饰器 | 说明 | 示例 |
|--------|------|------|
| **Inverter** | 反转结果 | Success → Failure |
| **Repeater** | 重复执行 N 次 | 执行3次后返回 Success |
| **UntilSuccess** | 重复直到成功 | 一直执行直到子节点返回 Success |
| **UntilFail** | 重复直到失败 | 一直执行直到子节点返回 Failure |
| **Succeeder** | 强制成功 | 无论结果都返回 Success |

## Inverter - 反转器

```
Inverter
└── FailureAction

结果: Success (失败被反转成成功)
```

```csharp
public class InverterNode : DecoratorNode
{
    public override NodeState Execute()
    {
        NodeState childState = children[0].Execute();

        return childState switch
        {
            NodeState.Success => NodeState.Failure,
            NodeState.Failure => NodeState.Success,
            NodeState.Running => NodeState.Running,
        };
    }
}
```

## Repeater - 重复器

```
Repeater (3次)
└── SuccessAction

结果: 重复3次后返回 Success
```

## UntilSuccess - 直到成功

```
UntilSuccess
└── FailureAction → Failure → 继续
             FailureAction → Failure → 继续
             SuccessAction → Success!

结果: Success
```

## UntilFail - 直到失败

```
UntilFail
└── SuccessAction → Success → 继续
             SuccessAction → Success → 继续
             FailureAction → Failure!

结果: Success
```

## Succeeder - 成功器

```
Succeeder
└── FailureAction

结果: Success (无论子节点结果)
```

## 使用场景

### 场景1: 检查条件不满足时执行替代行为

```
Selector
├── Sequence
│   ├── Condition: 敌人是否在视野？   → Failure
│   └── (不执行攻击)
└── Action: 巡逻                   → Success
```

### 场景2: 用 Inverter 实现"直到成功"

```
Inverter
└── Condition: 检查失败条件

结果被反转 = 直到条件成立才停止
```

### 场景3: 重复尝试

```
Repeater (3次)
└── Action: 尝试开门

结果: 最多尝试3次
```

## 配置示例

在 TreeConfig 中配置 Inverter：

```
Nodes:
  - id: "inv"
    nodeType: Inverter
    childIds: [child1]
```

## 注意事项

Decorator 节点**只有一个子节点**：
- 配置时 `childIds` 只能有一个元素
- 如果没有子节点，返回 Failure（大多数情况）

## 下一步
MVP 功能已完整！可选：更多节点类型、编辑器工具
