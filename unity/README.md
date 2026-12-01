# 圣斗士宇宙战 — Unity 工程

本目录是从旧 Godot 工程迁移出来的独立 Unity 工程；旧的 `game/` 目录只作为只读参考，不在此阶段删除或覆盖。

## 技术基线

- Unity Editor：6000.0.86f1（Unity 6.0 LTS patch）
- Render Pipeline：URP 17.0.4
- 目标：Android / iOS，横屏、离线单机
- 代码：C#，数据驱动（ScriptableObject）
- 不接入在线账号、云存档、广告、内购、PVP 或运行时联网依赖

## 打开工程

使用 Unity Hub 添加本目录，安装与工程版本一致的 Unity Editor。Android 构建需安装 Android Build Support、Android SDK & NDK Tools、OpenJDK 模块。iOS 最终构建需要 macOS 与 Xcode；Windows 不能直接完成 iOS 原生打包。

首次打开时 Unity Package Manager 需要解析并缓存工程依赖；完成后运行时不依赖网络。离线构建前应保留 Unity Editor、平台模块和 Package Cache。

## 当前阶段（2026-12-01）

Unity 工程已从最小骨架推进到战斗垂直切片基础层，已提交：
- 战斗角色运行时状态、物理/魔法/真实伤害、格挡、暴击、控制状态计时。
- 技能 ScriptableObject、8 槽技能配置校验、技能冷却/资源消耗和自建连招序列运行时。
- 离线多槽 JSON 存档服务、旧档备份和损坏主档回退。
- 横版角色移动脚本，内置键盘/手柄默认输入，并预留触屏输入桥接方法。
- 灰盒训练攻击、会追击并预告攻击的训练敌人、8 个明确标记为占位数据的训练技能，以及可在 Unity 菜单生成测试场景的 Editor 工具。
- 8 槽技能执行控制器，支持冷却、小宇宙消耗、物理/魔法伤害和基础控制效果。
- 控制效果优先级，避免弱控制覆盖强控制；受控期间禁止技能释放和触屏移动。
- EditMode 自动化测试代码。

这仍不是完整游戏：尚无正式人物/圣衣模型、动作、技能特效、正式职业 roster、完整连招 UI、正式移动端 HUD、剧情关卡或 Android 真机验收。灰盒场景生成器尚未在 Unity Editor 中运行；测试代码也尚未执行。

职业名单与技能数据必须从项目文档 v1.4 权威原文导入；缺少原文时不生成虚构条目。

## 目录规划

- `Assets/Scripts/Core`：启动与基础服务
- `Assets/Scripts/Data`：数据定义
- `Assets/Scripts/Combat`：战斗状态与伤害
- `Assets/Scripts/Skills`：技能系统
- `Assets/Scripts/Save`：离线多槽存档
- `Assets/Scripts/Editor`：编辑器校验工具
- `Assets/Tests`：自动化测试
- `Assets/Art`：经授权或原创的模型、材质、动画、音效与特效

## 免费官方包候选

按功能逐项启用，避免不必要依赖：Input System（触控/手柄输入）、Cinemachine（镜头）、AI Navigation（NPC 寻路）、Animation Rigging（骨骼约束）、Addressables（资源分组与本地加载）、Timeline（剧情演出）、ProBuilder（灰盒关卡）。这些包由 Unity Package Manager 分发；具体版本必须以当前 Editor 对应的 Package Manager 兼容列表为准。

## 生成灰盒战斗场景

在 Unity Editor 打开工程后，选择菜单：Saint Seiya → Build Combat Graybox Scene。工具会在 Assets/Scenes/Combat 下生成独立灰盒场景，并加入 Build Settings。默认操作：WASD/方向键移动、Space 跳跃、Left Shift 闪避、Left Ctrl 格挡、J 普攻、数字键 1–8 使用训练技能；手柄支持左摇杆、南键跳跃、东键闪避、左肩键格挡、西键普攻。SideViewCharacterMotor 与 TrainingAttackController 已公开触屏调用入口，但真正的移动端屏幕按钮/HUD 尚未完成。

灰盒胶囊和训练假人只用于验证输入、移动、伤害与控制流程，不是最终角色模型或美术验收资产。

## 质量门槛

1. 每次新增包都记录版本与许可证，并验证 Android ARM64。
2. 关键战斗逻辑必须有自动化测试。
3. 不使用未经授权的《圣斗士星矢 OL》模型、贴图、动作、音乐、客户端代码或 UI；以原创/授权资产实现相近的品质目标。
4. 不能在没有真机测试的情况下宣称性能达标。
