# 怪物追踪演示场景

## 场景设置

### 1. 创建地板
- 创建一个 Plane 作为地面
- Scale: (20, 1, 20)

### 2. 创建玩家
- 创建一个 Cube，位置: (0, 0.5, 0)
- Tag 设置为 "Player"
- 添加组件: `PlayerController`

### 3. 创建怪物
- 创建一个 Cube，位置: (8, 0.5, 8)
- 改为红色材质（方便辨认）
- 添加组件: `MonsterAI`
- 配置参数:
  - Detection Range: 10
  - Chase Speed: 4
  - Stop Distance: 1.5
  - Attack Range: 2
  - Attack Damage: 10
  - Patrol Speed: 2
  - Patrol Radius: 8

## 行为树逻辑

```
MonsterAI
└── Selector (优先级)
    ├── Sequence (追踪攻击)
    │   ├── IsPlayerInRangeCondition  检测玩家
    │   ├── ChasePlayerAction          追逐玩家
    │   └── AttackPlayerAction        攻击玩家
    └── Sequence (巡逻)
        ├── PatrolAction               巡逻移动
        └── IdleAction                 待机
```

### 执行逻辑

1. **检测玩家**：如果玩家在检测范围内(10)，执行追踪攻击
2. **追踪玩家**：向玩家位置移动
3. **攻击玩家**：靠近后进行攻击
4. **巡逻**：如果玩家不在范围内，在指定范围内巡逻

## 测试方法

1. 运行场景
2. 玩家使用 WASD 移动
3. 观察 Console 输出：
   - `[Detect]` - 玩家检测状态
   - `[Chase]` - 追逐状态
   - `[Attack]` - 攻击状态
   - `[Patrol]` - 巡逻状态
   - `[Idle]` - 待机状态

## 调试

- **黄色球体**：检测范围
- **红色球体**：攻击范围
- **青色球体**：巡逻范围

## 扩展

可以添加更多行为：
- 生命值管理
- 状态切换（追击/逃跑/巡逻）
- 音效和特效
- 路径规划
