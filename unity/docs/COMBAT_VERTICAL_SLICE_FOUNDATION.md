# 战斗运行时基础层（M3 起步）

## 本次新增

- Assets/Scripts/Save/LocalSaveService.cs：离线多槽 JSON 保存、槽位 ID 安全校验、旧档备份和主档损坏回退。
- Assets/Tests/EditMode/CombatRuntimeTests.cs：战斗伤害、格挡、死亡、控制状态和资源测试。
- Assets/Tests/EditMode/LocalSaveServiceTests.cs：存档往返、路径穿越拦截、未知槽位和备份恢复测试。
- Assets/Tests/EditMode/SkillRuntimeTests.cs：技能槽资源/冷却与连招顺序/超时测试。

- Assets/Scripts/Combat/CombatRuntime.cs：物理、魔法、真实伤害类型；生命、小宇宙、体力、防御、格挡、死亡；受击硬直、击倒、浮空、破防状态计时。
- Assets/Scripts/Combat/SideViewCharacterMotor.cs：横版 3D 平面移动、跳跃、闪避、格挡；内置键盘/手柄输入，公开触屏输入桥接方法。
- Assets/Scripts/Combat/CombatantRuntimeBehaviour.cs：将纯运行时战斗状态绑定到 Unity GameObject。
- Assets/Scripts/Combat/TrainingAttackController.cs：灰盒近战命中检测和训练假人伤害反馈，并公开触屏普攻入口。
- Assets/Scripts/Combat/TrainingDummyAI.cs：训练敌人追击、面向目标、攻击前摇、冷却和近战命中。
- Assets/Editor/CombatGrayboxSceneBuilder.cs：Unity 菜单生成训练场景、玩家、假人、地面、相机、测试材质和 8 个占位训练技能资产。
- Assets/Scripts/Skills/SkillSlotRuntime.cs：单技能槽冷却与小宇宙扣除；拦截资源不足、死亡/受控角色、冷却中和 ID 不匹配的释放请求。
- Assets/Scripts/Skills/CombatSkillController.cs：8 槽技能按键触发、冷却推进、资源消耗、物理/魔法伤害和控制效果应用。
- Assets/Scripts/Skills/SkillLoadoutDefinition.cs：固定 8 槽技能配置与重复技能 ID 校验。
- Assets/Scripts/Skills/ComboSequenceDefinition.cs：玩家自建连招序列、输入窗口、步骤顺序校验与超时重置。

## 已有数据定义

- Assets/Scripts/Skills/SkillDefinition.cs 已有技能 ScriptableObject 数据契约，本轮保留原字段与枚举，不覆盖其既有设计。
- 技能数据字段包括稳定 ID、显示名、说明、伤害类型、控制效果、基础威力、冷却和资源消耗。

## 设计约束与待办

- 这些是系统基础，不代表已完成正式角色动画、动画事件命中盒、连招编辑器、技能特效或 Boss 战。灰盒训练技能只是测试占位数据，不能作为 v1.4 正式技能名单。
- 职业名单、技能名称和数值不在此处虚构；必须从 v1.4 权威 roster/技能原文导入。
- DamageResolver 负责基础伤害估算；CombatantRuntime.ReceiveDamage 负责防御与格挡结算。调用方不得重复扣防。
- SkillSlotRuntime 当前将 SkillDefinition.ResourceCost 解释为小宇宙消耗；后续需依据 v1.4 技能资源规则扩展为多资源类型。
- 当前数值规则是可测试的初始实现，需与 v1.4 原文逐项对齐后再冻结。

## 当前验证状态

测试代码已加入 Unity EditMode 测试程序集，但尚未在 Unity Editor/Batchmode 中执行。此处只能确认代码已提交，不能报告测试通过或 Android 构建成功。灰盒场景生成器也尚未运行；需先安装匹配版本的 Unity Editor。连招编辑 UI、动画取消窗口、技能 VFX 和正式命中动画仍未实现。

## 后续工作

1. 加入自动化 EditMode 测试：防御减伤、真实伤害、暴击、格挡、死亡边界、资源不足、冷却、控制优先级和异常输入。
2. 建立统一 CombatAction 命中结算管线，避免伤害计算重复扣防。
3. 完成横版移动、跳跃、闪避、格挡与训练敌人追击/攻击前摇的交互验证。
4. 将灰盒技能释放从球形重叠检测升级为动画事件驱动的可配置命中盒。
5. 完成 8 槽技能配置与自建连招编辑 UI。
6. 建立移动端 HUD 和屏幕触控按钮，覆盖移动、普攻、闪避、格挡和 8 槽技能。
7. 用 v1.4 权威 roster 和技能资料替换灰盒占位数据；正式数据导入前不得将占位技能当作成品。
