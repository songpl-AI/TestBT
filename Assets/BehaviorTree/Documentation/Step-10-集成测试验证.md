# Step 10: 集成测试验证

## 目标
验证 Phase 1 和 Phase 2 实现的行为树核心功能是否正确工作。

## 测试文件

`Assets/BehaviorTree/Runtime/Test/BehaviorTreeTest.cs`

## 运行方式

1. 在 Unity 中创建空 GameObject（如 `BT_Test`）
2. 挂载 `BehaviorTreeTest.cs` 组件
3. 确保 `Run On Start` 勾选
4. Play 模式运行
5. 观察 Console 输出

## 测试用例

### Test 1: Sequence 全部成功
```
Sequence → [Success] → [Success] → [Success]
预期: Success
```

### Test 2: Sequence 遇到 Failure
```
Sequence → [Success] → [Failure] → [Success(不执行)]
预期: Failure
```

### Test 3: Sequence 遇到 Running
```
Sequence → [Success] → [Running(3帧)] → [Success]
帧1: Running
帧2: Running
帧3: Success
```

### Test 4: Selector 全部 Failure
```
Selector → [Failure] → [Failure] → [Failure]
预期: Failure
```

### Test 5: Selector 遇到 Success
```
Selector → [Failure] → [Success] → [Success(不执行)]
预期: Success
```

### Test 6: Selector 遇到 Running
```
Selector → [Failure] → [Running(3帧)] → [Success(不执行)]
帧1: Running
帧2: Running
帧3: Success
```

### Test 7: 复杂树结构
```
Selector
├── Sequence
│   ├── [Failure]
│   └── [Success(不执行)]
└── Sequence
    ├── [Success]
    └── [Success]
预期: Success (第一个Sequence失败，执行第二个)
```

## 预期输出

```
=== 行为树测试开始 ===

--- Test: Sequence 全部成功 ---
✓ 全部Success: Success (预期: Success)

--- Test: Sequence 遇到 Failure ---
✓ 停在FailureAction: Failure (预期: Failure)
✓ 第二次调用: Failure (预期: Failure)

--- Test: Sequence 遇到 Running ---
✓ 第1次 Tick: Running (预期: Running)
✓ 第2次 Tick: Running (预期: Running)
✓ 第3次 Tick (完成): Success (预期: Success)

--- Test: Selector 全部 Failure ---
✓ 全部Failure: Failure (预期: Failure)

--- Test: Selector 遇到 Success ---
✓ 停在SuccessAction: Success (预期: Success)

--- Test: Selector 遇到 Running ---
✓ 第1次 Tick: Running (预期: Running)
✓ 第2次 Tick: Running (预期: Running)
✓ 第3次 Tick (完成): Success (预期: Success)

--- Test: 复杂树结构 ---
✓ 复杂树结果: Success (预期: Success)

=== 行为树测试完成 ===
```

## 验收清单

Phase 1 & 2 验收标准：

- [ ] Sequence: A→B→C 全部成功返回 Success
- [ ] Sequence: A→B(Failure)→C 不执行，返回 Failure
- [ ] Selector: A(Failure)→B→C 返回 B 的结果
- [ ] Selector: A(Success)→B→C 返回 A 的结果
- [ ] Update 每帧调用 tree.Tick()
- [ ] 返回 Running 的节点下次继续执行

## 如果测试失败

1. 检查 Console 是否有 ✗ 标记
2. 确认代码是否正确
3. 重新导入脚本
4. 删除 Assembly-CSharp.csproj 重新生成

## 下一步
测试通过后，进入 **Phase 3: 配置化**。
