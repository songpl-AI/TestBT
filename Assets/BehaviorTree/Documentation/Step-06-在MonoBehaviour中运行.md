# Step 06: 在 MonoBehaviour 中运行

## 目标
创建 `BehaviorTreeRunner`，让行为树能够挂载到 Unity GameObject 上运行。

## 设计

```csharp
public class BehaviorTreeRunner : MonoBehaviour
{
    [SerializeField]
    protected Node treeRoot;

    private BehaviorTree behaviorTree;

    protected virtual void Start()
    {
        behaviorTree = new BehaviorTree(treeRoot);
    }

    protected virtual void Update()
    {
        if (behaviorTree == null) return;
        behaviorTree.Tick();
    }
}
```

## 使用方式

### 1. 创建继承类

```csharp
/// <summary>
/// 具体AI的行为树运行器
/// </summary>
public class EnemyAI : BehaviorTreeRunner
{
    protected override void Start()
    {
        base.Start();

        // 构建行为树
        var root = new SequenceNode();
        root.AddChild(new CheckEnemyAction());
        root.AddChild(new AttackAction());

        SetRoot(root);
    }
}
```

### 2. 挂载到 GameObject

```
Hierarchy:
  Enemy (GameObject)
    └── BehaviorTreeRunner (挂载)
```

### 3. 在 Inspector 中配置

将根节点拖入 `treeRoot` 字段，或在子类中代码构建。

## 执行流程

```
Unity 引擎循环
│
├── Start()
│   └── behaviorTree = new BehaviorTree(treeRoot)
│
├── Update (第1帧)
│   └── behaviorTree.Tick()
│       └── root.Execute()
│           └── ...
│
├── Update (第2帧)
│   └── behaviorTree.Tick()  ← 继续执行
│       └── root.Execute()
│           └── ...
│
└── ...
```

## 为什么要 virtual 和 protected？

```csharp
protected virtual void Start() { ... }
protected virtual void Update() { ... }
```

允许子类：
- 完全覆写（override）
- 在前后添加逻辑
- 调用 `base.Start()` 保持基础功能

## 子类扩展示例

```csharp
public class LoggingTreeRunner : BehaviorTreeRunner
{
    protected override void Start()
    {
        Debug.Log($"[{gameObject.name}] 初始化行为树");
        base.Start();
    }

    protected override void Update()
    {
        var state = GetState();
        if (state == NodeState.Running)
        {
            // 只打印 Running 状态的切换
        }
        base.Update();
    }
}
```

## 验证方式

在 Unity 中：
1. 创建一个测试脚本继承 `BehaviorTreeRunner`
2. 在 `Start()` 中构建简单树
3. 挂载到 GameObject
4. Play，观察 Console 输出

## 下一步
Phase 2 运行时核心已完成。接下来进入 **Phase 3: 配置化**。
