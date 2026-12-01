# 战斗运行时基础层（M3 起步）

## 已实现基础

- `Assets/Scripts/Combat/CombatRuntime.cs`：物理、魔法、真实伤害；生命、小宇宙、体力、防御、格挡、死亡；受击硬直、击倒、浮空、破防状态计时。
- `Assets/Scripts/Combat/CombatHitResolver.cs`：统一命中结算入口。校验攻击者/目标有效性，统一执行防御、格挡、暴击和控制效果；普攻、技能和训练敌人攻击共用此管线。
- `CombatRuntime.ApplyControl`：控制效果按优先级覆盖；弱控制不会覆盖或延长更强控制，同级控制可刷新持续时间。
- `Assets/Scripts/Combat/SideViewCharacterMotor.cs`：横版 3D 平面移动、跳跃、闪避、格挡；内置键盘/手柄输入，公开触屏输入桥接方法。
- `Assets/Scripts/Combat/CombatantRuntimeBehaviour.cs`：将纯运行时战斗状态绑定到 Unity GameObject。
- `Assets/Scripts/Combat/TrainingAttackController.cs`：灰盒近战命中检测、统一伤害结算和触屏普攻入口。
- `Assets/Scripts/Combat/TrainingDummyAI.cs`：训练敌人追击、面向目标、攻击前摇、冷却和统一伤害结算；死亡或受控时取消待执行攻击。
- `Assets/Scripts/Skills/SkillDefinition.cs`：技能 ScriptableObject 数据契约。
- `Assets/Scripts/Skills/SkillSlotRuntime.cs`：单技能槽冷却与小宇宙扣除；拦截资源不足、死亡/受控角色、冷却中和 ID 不匹配的释放请求。
- `Assets/Scripts/Skills/CombatSkillController.cs`：8 槽技能按键触发、冷却推进、资源消耗、暴击和统一命中结算；可绑定玩家配置的连招定义，向 HUD 层广播步骤进度。
- `Assets/Scripts/Skills/SkillLoadoutDefinition.cs`：固定 8 槽技能配置与重复技能 ID 校验。
- `Assets/Scripts/Skills/ComboSequenceDefinition.cs`：玩家自建连招序列、输入窗口、步骤顺序校验、错误输入重置与超时重置。
- `Assets/Scripts/Save/LocalSaveService.cs`：离线多槽 JSON 保存、槽位 ID 安全校验、旧档备份和主档损坏回退。
- `Assets/Editor/CombatGrayboxSceneBuilder.cs`：Unity 菜单生成训练场景、玩家、假人、地面、相机、测试材质和 8 个占位训练技能资产。
- EditMode 测试覆盖战斗伤害、格挡、死亡、控制优先级、统一命中管线、资源/冷却与连招顺序/超时。

## 本轮修正

- 原先三个攻击脚本各自处理伤害，现统一调用 `CombatHitResolver`，避免防御、格挡和控制效果在不同攻击来源中分叉。
- 技能暴击现在将暴击标记和配置倍率交给目标端统一结算，修正原实现中先乘暴击倍率却没有走暴击参数的隐患。
- 训练敌人在死亡或受控期间取消攻击前摇，避免控制结束后补发过期攻击。
- 自动结构检查已纳入 `CombatHitResolver.cs`。

## 设计约束与待办

- 这些是系统基础，不代表已完成正式角色动画、动画事件命中盒、连招编辑器、技能特效或 Boss 战。灰盒训练技能只是测试占位数据，不能作为 v1.4 正式技能名单。
- 职业名单、技能名称和数值不在此处虚构；必须从 v1.4 权威 roster/技能原文导入。
- `DamageResolver` 负责基础伤害估算；`CombatHitResolver` 是攻击结算入口；`CombatantRuntime.ReceiveDamage` 负责目标防御、格挡和暴击结算。调用方不得重复扣防。
- `SkillSlotRuntime` 当前将 `SkillDefinition.ResourceCost` 解释为小宇宙消耗；后续需依据 v1.4 技能资源规则扩展为多资源类型。
- 当前数值规则是可测试的初始实现，需与 v1.4 原文逐项对齐后再冻结。

## 当前验证状态

测试代码已加入 Unity EditMode 测试程序集，但尚未在 Unity Editor/Batchmode 中执行。结构验证只能确认工程文件、程序集配置和版本锁定，不等于 C# 编译、Unity 测试通过或 Android 构建成功。灰盒场景生成器也尚未运行；需先安装匹配版本的 Unity Editor。连招编辑 UI、动画取消窗口、技能 VFX 和正式命中动画仍未实现。

## 后续工作

1. 完成 C# 编译与 Unity EditMode 测试（需要安装匹配版本 Unity Editor）。
2. 将灰盒技能释放从球形重叠检测升级为动画事件驱动的可配置命中盒。
3. 完成横版移动、跳跃、闪避、格挡与训练敌人追击/攻击前摇的实机交互验证。
4. 完成 8 槽技能配置与自建连招编辑 UI。
5. 建立移动端 HUD 和屏幕触控按钮，覆盖移动、普攻、闪避、格挡和 8 槽技能。
6. 用 v1.4 权威 roster 和技能资料替换灰盒占位数据；正式数据导入前不得将占位技能当作成品。
