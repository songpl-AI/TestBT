# Step 07: 节点配置数据结构

## 目标
设计用于描述行为树节点配置的数据结构。

## 核心问题

代码构建行为树：
```csharp
var root = new SequenceNode();
root.AddChild(new ActionA());
root.AddChild(new ActionB());
```

配置构建行为树：
```
我们需要一种方式，能够"描述"这个结构，然后用代码解析它来构建树。
```

## 数据结构设计

### NodeData - 单个节点

```csharp
[Serializable]
public class NodeData
{
    public string id;           // 唯一标识
    public NodeType nodeType;   // 节点类型
    public string name;         // 显示名称
    public string parameters;   // JSON参数字符串
    public List<string> childIds; // 子节点ID列表
}
```

### TreeConfigData - 整棵树

```csharp
[Serializable]
public class TreeConfigData
{
    public string rootId;       // 根节点ID
    public List<NodeData> nodes; // 所有节点
}
```

## 为什么这样设计？

### 1. 为什么用 ID 而非直接引用？

```csharp
// ❌ 直接引用的问题
public class NodeData
{
    public Node node; // Unity不支持序列化Node
}

// ✓ ID引用的好处
public class NodeData
{
    public string childIds; // 通过ID关联，序列化友好
}
```

### 2. 为什么用 JSON 字符串存参数？

```csharp
public string parameters = "{}";
```

这样可以存储任意参数：
```json
{
    "speed": 5.0,
    "targetTag": "Player",
    "distance": 10.0
}
```

### 3. 为什么用 List<string> 而非简单数组？

保持顺序，组合节点（如Sequence、Selector）的子节点顺序很重要。

## 配置示例

```
TreeConfigData:
  rootId: "root"

  nodes:
  - id: "root"
    type: Sequence
    children: ["check", "action"]

  - id: "check"
    type: Condition
    parameters: {"target": "Player"}

  - id: "action"
    type: Action
    parameters: {"anim": "Attack"}
```

对应树结构：
```
Sequence (root)
└── Condition (check)
└── Action (action)
```

## 下一步
创建 ScriptableObject 形式的 TreeConfig。
