# Unity 行为树 (BehaviorTree) MVP 完整总结

## 一、项目概述

### 1.1 目标
在 Unity 中实现一个轻量级的行为树系统，支持配置化，无需插件。

### 1.2 核心特性
- 纯代码实现，无第三方依赖
- 支持 ScriptableObject 配置化
- 运行时构建，无需预编译
- 可扩展的节点注册机制

---

## 二、架构设计

### 2.1 整体结构

```
Assets/BehaviorTree/
├── Documentation/           # 文档
│   ├── 00-设计文档.md       # 设计理念
│   ├── Plan.md              # 开发计划
│   └── Step-*.md            # 各步骤详细文档
└── Runtime/
    ├── Core/                 # 核心运行时
    │   ├── Node.cs          # 节点基类
    │   ├── NodeState.cs     # 节点状态枚举
    │   ├── BehaviorTree.cs   # 行为树运行时
    │   ├── BehaviorTreeRunner.cs  # MonoBehaviour包装
    │   └── TreeBuilder.cs   # 配置构建器
    ├── Nodes/                # 节点实现
    │   ├── SequenceNode.cs   # 顺序节点
    │   ├── SelectorNode.cs   # 选择节点
    │   ├── ActionNode.cs     # 行为节点基类
    │   ├── DecoratorNode.cs  # 装饰器节点
    │   ├── Conditions/ConditionNodes.cs  # 条件节点
    │   └── Test/TestNodes.cs # 测试用节点
    ├── Config/               # 配置相关
    │   ├── NodeData.cs      # 节点配置数据
    │   └── TreeConfig.cs    # ScriptableObject配置
    └── Test/                 # 测试
        ├── BehaviorTreeTest.cs
        ├── TreeConfigBuildTest.cs
        └── DecoratorTest.cs
```

### 2.2 核心概念

#### NodeState - 节点执行状态

| 状态 | 含义 | 使用场景 |
|------|------|----------|
| `Success` | 执行成功 | 行为完成/条件满足 |
| `Failure` | 执行失败 | 行为失败/条件不满足 |
| `Running` | 运行中 | 行为需要多帧完成 |

**为什么需要 Running 状态？**
- 行为树需要跨帧执行（如"移动到目标"）
- Running 告诉上层"这个节点还没完，下次继续"

#### 节点分类

```
Node (抽象基类)
├── CompositeNode (组合节点)
│   ├── SequenceNode  # 顺序执行（全成功才成功）
│   └── SelectorNode  # 选择执行（有成功就成功）
├── DecoratorNode (装饰器节点)
│   ├── InverterNode      # 反转结果
│   ├── RepeaterNode       # 重复N次
│   ├── UntilSuccessNode   # 直到成功
│   └── UntilFailNode      # 直到失败
├── ActionNode (行为节点)
└── ConditionNode (条件节点)
```

---

## 三、节点详解

### 3.1 组合节点 (Composite)

#### Sequence - 顺序执行

```
语义：全成功才成功，遇失败即停止
```

```csharp
Sequence
├── Check: 前方是否有障碍？  → Success
├── Action: 向前移动        → Success
└── Action: 播放脚步声      → Success

结果: Success (全部成功)
```

```csharp
Sequence
├── Check: 前方是否有障碍？  → Success
├── Action: 向前移动        → Failure (撞墙)
└── Action: 播放脚步声      → (不执行)

结果: Failure (中途失败)
```

#### Selector - 选择执行

```
语义：有成功就成功，遇成功即停止
```

```csharp
Selector
├── Check: 敌人是否在近战范围？  → Failure
├── Check: 敌人是否在远程范围？  → Success
│   └── 执行远程攻击
└── Action: 移动接近敌人       → (不执行)

结果: Success (找到可行方案)
```

### 3.2 装饰器节点 (Decorator)

| 装饰器 | 说明 | 示例 |
|--------|------|------|
| `Inverter` | 反转结果 | Success→Failure, Failure→Success |
| `Repeater` | 重复N次 | 执行子节点N次后返回Success |
| `UntilSuccess` | 直到成功 | 重复直到子节点返回Success |
| `UntilFail` | 直到失败 | 重复直到子节点返回Failure |
| `Succeeder` | 强制成功 | 无论子节点结果都返回Success |

### 3.3 行为/条件节点

| 节点 | 说明 | 返回值 |
|------|------|--------|
| `SuccessAction` | 总是成功 | Success |
| `FailureAction` | 总是失败 | Failure |
| `RunningAction` | 模拟异步 | Running(3次后Success) |
| `SuccessCondition` | 条件成功 | Success |
| `FailureCondition` | 条件失败 | Failure |

---

## 四、运行时

### 4.1 BehaviorTree 运行时

```csharp
public class BehaviorTree
{
    private Node rootNode;

    public NodeState Tick()
    {
        return rootNode.Execute();
    }
}
```

### 4.2 BehaviorTreeRunner MonoBehaviour

```csharp
public class BehaviorTreeRunner : MonoBehaviour
{
    [SerializeField] protected Node treeRoot;
    private BehaviorTree behaviorTree;

    protected virtual void Start()
    {
        behaviorTree = new BehaviorTree(treeRoot);
    }

    protected virtual void Update()
    {
        behaviorTree?.Tick();
    }
}
```

---

## 五、配置化

### 5.1 TreeConfig ScriptableObject

```csharp
[CreateAssetMenu(menuName = "BehaviorTree/Tree Config")]
public class TreeConfig : ScriptableObject
{
    public string rootId;
    public NodeDataList nodes;
}
```

### 5.2 NodeData 配置结构

```csharp
[Serializable]
public class NodeData
{
    public string id;           // 唯一标识
    public NodeType nodeType;   // 节点类型
    public string name;         // 显示名称
    public string actionType;    // Action/Condition类型
    public string parameters;    // JSON参数字符串
    public List<string> childIds; // 子节点ID列表
}
```

### 5.3 TreeBuilder 构建器

```csharp
public class TreeBuilder
{
    // 注册 Action 类型
    public static void RegisterAction(string typeName, Func<Node> creator);

    // 从配置构建树
    public Node Build(TreeConfig config);
}
```

### 5.4 配置示例

```
TreeConfig:
├── Root Id: root
└── Nodes:
    ├── [0] id=root, type=Selector
    │   └── childIds: [check, action]
    ├── [1] id=check, type=Condition
    │   └── actionType: SuccessCondition
    └── [2] id=action, type=Action
        └── actionType: SuccessAction
```

对应树结构：
```
Selector (root)
├── Condition (check) → SuccessCondition
└── Action (action) → SuccessAction
```

---

## 六、使用方式

### 6.1 代码方式构建

```csharp
var root = new SequenceNode();
root.AddChild(new SuccessAction());
root.AddChild(new FailureAction());
root.AddChild(new SuccessAction()); // 不会执行到

var tree = new BehaviorTree(root);
NodeState result = tree.Tick(); // → Failure
```

### 6.2 配置方式构建

```csharp
// 1. 创建 TreeConfig Asset
//    Assets > Create > BehaviorTree > Tree Config

// 2. 在 Inspector 中配置节点关系

// 3. 运行时加载
[SerializeField] private TreeConfig treeConfig;
private TreeBuilder builder = new TreeBuilder();

void Start()
{
    Node root = builder.Build(treeConfig);
    var tree = new BehaviorTree(root);
}
```

### 6.3 自定义 Action

```csharp
// 1. 创建自定义 Action 类
public class MyAction : ActionNode
{
    protected override NodeState OnExecute()
    {
        // 你的逻辑
        if (someCondition)
            return NodeState.Success;
        return NodeState.Failure;
    }
}

// 2. 注册到 TreeBuilder
TreeBuilder.RegisterAction("MyAction", () => new MyAction());
```

---

## 七、执行流程图

### 7.1 Tick 执行流程

```
Update()
  └── BehaviorTree.Tick()
        └── root.Execute()
              ├── child[0].Execute()
              │     └── ...
              └── child[1].Execute()
                    └── ...

(返回 Running 时，下次 Tick 继续执行)
```

### 7.2 配置构建流程

```
TreeConfig (ScriptableObject)
      │
      │ Inspector 编辑
      ▼
TreeConfig.rootId / nodes
      │
      │ TreeBuilder.Build()
      ▼
Dictionary<id, Node>  (创建所有节点)
      │
      │ 建立父子关系
      ▼
Node root  (返回根节点)
      │
      │ new BehaviorTree(root)
      ▼
BehaviorTree 实例
```

---

## 八、测试验证

| 测试 | 预期 | 结果 |
|------|------|------|
| Sequence [Success,Success,Success] | Success | ✓ |
| Sequence [Success,Failure,*] | Failure | ✓ |
| Sequence [Success,Running,Running,Success] | Success | ✓ |
| Selector [Failure,Success,*] | Success | ✓ |
| Selector [Failure,Failure,Failure] | Failure | ✓ |
| Inverter [Failure] | Success | ✓ |
| Inverter [Success] | Failure | ✓ |
| Repeater(3) [Success] | Success | ✓ |
| UntilSuccess [Failure,Failure,Success] | Success | ✓ |
| UntilFail [Success,Success,Failure] | Success | ✓ |

---

## 九、扩展指南

### 9.1 添加新的 Action 类型

```csharp
// 1. 创建类
public class MoveToTargetAction : ActionNode
{
    protected override NodeState OnExecute()
    {
        // 实现移动逻辑
        return NodeState.Running;
    }
}

// 2. 注册
TreeBuilder.RegisterAction("MoveToTargetAction", () => new MoveToTargetAction());

// 3. 在配置中使用 actionType: "MoveToTargetAction"
```

### 9.2 添加新的 Decorator

```csharp
public class MyDecorator : DecoratorNode
{
    public override NodeState Execute()
    {
        // 修改子节点行为
        NodeState childState = children[0].Execute();
        // ...
        return modifiedState;
    }
}
```

### 9.3 在 NodeType 添加新类型

```csharp
public enum NodeType
{
    Sequence,
    Selector,
    Action,
    Condition,
    Inverter,
    Repeater,
    UntilSuccess,
    UntilFail,
    // 添加新类型
    MyNewDecorator,
}
```

然后在 TreeBuilder.CreateNode() 中添加处理。

---

## 十、常见问题

### Q: 为什么 Action 节点没有子节点？
A: Action 是叶子节点，执行具体行为，不需要子节点。

### Q: Running 状态有什么用？
A: 允许行为跨帧执行。返回 Running 的节点会在下一帧继续执行。

### Q: Sequence 和 Selector 有什么区别？
A: Sequence 需要全部成功，Selector 需要有成功就行。

### Q: 如何调试行为树？
A: 可以通过 Debug.Log 输出节点执行状态，或在 BehaviorTreeRunner 中添加日志。

---

## 十一、后续可添加功能

- [ ] 可视化编辑器（节点连线编辑）
- [ ] 变量上下文（节点间共享数据）
- [ ] 事件系统（等待事件触发）
- [ ] 更多装饰器（Limit、Timeout等）
- [ ] 运行时可视化调试
