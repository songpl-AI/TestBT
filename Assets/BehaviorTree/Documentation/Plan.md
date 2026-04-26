# 行为树 MVP 实现计划

## 目标
在 Unity 中实现一个轻量级的行为树系统，支持配置化，无需插件。

---

## 阶段划分

### Phase 1: 核心节点实现 ✓
**目标：** 实现行为树的基础节点类型，跑通基本执行流程

**已完成节点：**
- [x] Node 基类
- [x] NodeState 枚举
- [x] SequenceNode
- [x] SelectorNode
- [x] ActionNode
- [x] 测试用节点 (SuccessAction, FailureAction, RunningAction)

| Step | 内容 | 状态 |
|------|------|------|
| 1 | 项目结构、Node基类、NodeState枚举 | ✓ |
| 2 | Sequence 顺序执行节点 | ✓ |
| 3 | Selector 选择节点 | ✓ |
| 4 | Action 行为节点基类 | ✓ |

**验收标准：**
- [ ] Sequence: A→B→C 全部成功返回 Success
- [ ] Sequence: A→B(Failure)→C 不执行，返回 Failure
- [ ] Selector: A(Failure)→B→C 返回 B 的结果
- [ ] Selector: A(Success)→B→C 返回 A 的结果

---

### Phase 2: 运行时核心 ✓
**目标：** 实现 BehaviorTree Runner，让节点真正跑起来

**已完成：**
- [x] BehaviorTree 运行时类
- [x] BehaviorTreeRunner MonoBehaviour

| Step | 内容 | 状态 |
|------|------|------|
| 5 | BehaviorTree Runner（运行时） | ✓ |
| 6 | 在 MonoBehaviour 中运行 | ✓ |

**验收标准：**
- [ ] Update 每帧调用 tree.Tick()
- [ ] 返回 Running 的节点下次继续执行
- [ ] 能切换不同配置的 Tree

---

### Phase 3: 配置化 ✓
**目标：** 用 ScriptableObject 配置行为树，实现数据与代码分离

**已完成：**
- [x] 节点配置数据结构 (NodeData)
- [x] ScriptableObject 定义 TreeConfig
- [x] TreeBuilder：根据配置构建树

| Step | 内容 | 状态 |
|------|------|------|
| 7 | 节点配置数据结构 | ✓ |
| 8 | ScriptableObject 定义 TreeConfig | ✓ |
| 9 | TreeBuilder：根据配置构建树 | ✓ |

**验收标准：**
- [x] TreeBuilder 根据配置构建树
- [x] Action 注册机制工作正常
- [ ] 创建 TreeConfig asset (需手动在Unity中创建)
- [ ] 在 Inspector 中配置节点关系
- [ ] 运行时刻加载配置并执行

---

### Phase 4: 验证与扩展
**目标：** 完整验证系统，添加更多节点类型

| Step | 内容 | 状态 |
|------|------|------|
| 10 | 集成测试验证 | ✓ |
| 11 | Condition 条件节点 | ✓ |
| 12 | Decorator 装饰节点 | ✓ |

---

## 执行顺序

```
Phase 1 (基础节点)
    ↓
Phase 2 (运行时)
    ↓
Phase 4 (验证 - 跑测试)
    ↓
Phase 3 (配置化)
    ↓
Phase 4 续 (更多节点)
```

**每一步的约束：**
1. 完成代码实现
2. 更新对应 Step 的 md 文档
3. 通过简单测试验证
4. 再进行下一步

---

## 当前状态
- **Phase 1 已完成！** 核心节点
- **Phase 2 已完成！** 运行时
- **Phase 3 已完成！** 配置化
- **Phase 4 已完成！** 所有节点类型
- **MVP 功能完整！**
