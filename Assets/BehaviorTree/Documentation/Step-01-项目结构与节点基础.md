# Step 01: 项目结构与节点基础

## 目标
创建行为树系统的文件夹结构，并实现节点的基础框架。

## 文件夹结构

```
Assets/BehaviorTree/
├── Documentation/     # 文档目录
├── Runtime/
│   ├── Core/         # 核心运行时（行为树 runner）
│   └── Nodes/        # 节点实现
└── Editor/           # 编辑器工具
```

## 节点基础概念

行为树由节点组成，每个节点有三种执行状态：

| 状态 | 含义 | 说明 |
|------|------|------|
| `Success` | 成功 | 节点执行成功 |
| `Failure` | 失败 | 节点执行失败 |
| `Running` | 运行中 | 节点需要继续执行（异步） |

### 为什么需要 Running 状态？
很多行为不能在一帧内完成（比如"移动到目标点"），需要跨帧执行。Running状态让行为树知道"这个节点还没完，下次继续"。

## 节点分类

```
Node (基类)
├── CompositeNode   (组合节点) - 控制子节点执行逻辑
│   ├── Sequence    - 顺序执行，全部成功才成功
│   └── Selector    - 选择第一个成功的执行
├── DecoratorNode   (装饰节点) - 修改子节点行为
└── ActionNode      (行为节点) - 执行具体行为
```

## 本步实现

### 1. NodeState 枚举
定义节点执行状态。

### 2. Node 基类
所有节点的抽象基类，提供：
- `Execute()` 方法：执行节点
- `children` 列表：存储子节点（部分节点类型使用）

### 3. 代码

**NodeState.cs**
```csharp
namespace BehaviorTree
{
    /// <summary>
    /// 节点执行状态
    /// </summary>
    public enum NodeState
    {
        /// <summary>成功</summary>
        Success,
        /// <summary>失败</summary>
        Failure,
        /// <summary>运行中（需要继续执行）</summary>
        Running
    }
}
```

**Node.cs**
```csharp
using System.Collections.Generic;

namespace BehaviorTree
{
    /// <summary>
    /// 行为树节点基类
    /// </summary>
    public abstract class Node
    {
        /// <summary>
        /// 子节点列表
        /// </summary>
        protected List<Node> children = new List<Node>();

        /// <summary>
        /// 获取或设置父节点
        /// </summary>
        public Node Parent { get; set; }

        /// <summary>
        /// 执行节点逻辑
        /// </summary>
        /// <returns>节点执行状态</returns>
        public abstract NodeState Execute();

        /// <summary>
        /// 添加子节点
        /// </summary>
        public void AddChild(Node child)
        {
            child.Parent = this;
            children.Add(child);
        }

        /// <summary>
        /// 移除子节点
        /// </summary>
        public void RemoveChild(Node child)
        {
            children.Remove(child);
        }

        /// <summary>
        /// 清空子节点
        /// </summary>
        public void ClearChildren()
        {
            children.Clear();
        }
    }
}
```

## 验证方式

暂无。等待后续步骤添加测试。

## 下一步
实现 Sequence（顺序执行）组合节点。
