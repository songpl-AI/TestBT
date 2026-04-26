# Step 08-09: ScriptableObject 配置与 TreeBuilder

## 目标
实现配置化行为树的核心：
1. `TreeConfig` - ScriptableObject 形式存储配置
2. `TreeBuilder` - 根据配置构建运行时树

## TreeConfig - ScriptableObject

```csharp
[CreateAssetMenu(fileName = "NewTreeConfig", menuName = "BehaviorTree/Tree Config")]
public class TreeConfig : ScriptableObject
{
    [SerializeField]
    private TreeConfigData configData = new TreeConfigData();

    public TreeConfigData ConfigData => configData;
}
```

**创建方式：**
```
Assets > Create > BehaviorTree > Tree Config
```

## TreeBuilder - 构建器

```csharp
public class TreeBuilder
{
    public Node Build(TreeConfig config)
    {
        // 1. 创建所有节点
        // 2. 建立父子关系
        // 3. 返回根节点
    }
}
```

## 构建流程

```
TreeConfig (ScriptableObject)
    │
    │  Serialize
    ▼
TreeConfigData (运行时数据)
    │
    │  TreeBuilder.Build()
    ▼
Node (运行时树)
```

## 使用示例

### 1. 创建配置 Asset

```
Assets
└── Configs
    └── EnemyAI.asset (TreeConfig)
```

### 2. 在 Inspector 中配置

```
TreeConfig Inspector:
├── Root Id: "root"
└── Nodes:
    ├── [0] id="root", type=Sequence, children=[check, action]
    ├── [1] id="check", type=Condition, params={...}
    └── [2] id="action", type=Action, params={...}
```

### 3. 运行时加载

```csharp
public class EnemyAI : BehaviorTreeRunner
{
    [SerializeField] private TreeConfig treeConfig;
    private TreeBuilder builder = new TreeBuilder();

    protected override void Start()
    {
        if (treeConfig != null)
        {
            Node root = builder.Build(treeConfig);
            SetRoot(root);
        }
    }
}
```

## 当前限制

目前 `TreeBuilder` 的 `CreateActionNode` 和 `CreateConditionNode` 是简化实现：

```csharp
private Node CreateActionNode(NodeData data)
{
    // 默认返回 SuccessAction
    // 后续需要根据 parameters 或注册机制创建具体 Action
    return new SuccessAction();
}
```

## 扩展方向

后续可以改进：

1. **注册机制**：根据 Action 类型名字符串创建对应实例
2. **参数解析**：将 JSON parameters 解析为具体参数
3. **编辑器工具**：可视化编辑节点关系

## 下一步
完善配置化，创建可实际使用的配置示例，并验证构建流程。
