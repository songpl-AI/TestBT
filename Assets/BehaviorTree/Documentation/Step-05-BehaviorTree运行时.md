# Step 05: BehaviorTree 运行时

## 目标
实现行为树的运行时核心，让节点能够在游戏运行时被调用。

## 核心问题

之前我们实现的节点，调用一次 `Execute()` 就会完整执行整个树。但实际游戏中：
- AI 需要每帧（Update）决策
- 行为可能跨帧（如移动、等待）
- 需要持续运行

**解决方案：** `BehaviorTree` 类作为运行时包装者。

## 设计

```csharp
public class BehaviorTree
{
    private Node rootNode;

    public BehaviorTree(Node root)
    {
        rootNode = root;
    }

    /// <summary>
    /// 每帧调用
    /// </summary>
    public NodeState Tick()
    {
        return rootNode.Execute();
    }
}
```

### Tick vs Execute

| 方法 | 调用者 | 频率 |
|------|--------|------|
| `node.Execute()` | 父节点或Tree | 每次父节点执行时 |
| `tree.Tick()` | 游戏逻辑 (Update) | 每帧 |

### 执行流程

```
游戏循环
│
├── Update
│   └── tree.Tick()
│       └── root.Execute()
│           ├── child[0].Execute() → ?
│           ├── child[1].Execute() → ?
│           └── ...
│
├── Update
│   └── tree.Tick()
│       └── root.Execute()  ← 继续上次的断点
│           └── ...
│
└── ...
```

## 为什么需要单独的 BehaviorTree 类？

### 职责分离

```
BehaviorTree (运行时管理器)
├── 持有根节点引用
├── Tick() - 驱动整个树
└── 管理整体状态

Node (节点逻辑)
├── Execute() - 节点自身逻辑
└── children - 子节点引用
```

### 扩展性

未来可以添加：
- 变量上下文
- 事件系统
- 中断/恢复
- 可视化调试

不影响节点本身的设计。

## 验证方式

```csharp
var tree = new BehaviorTree(sequenceRoot);

// 模拟游戏循环
tree.Tick();  // 第一帧
tree.Tick();  // 第二帧
tree.Tick();  // 第三帧
```

## 下一步
在 MonoBehaviour 中运行行为树。
