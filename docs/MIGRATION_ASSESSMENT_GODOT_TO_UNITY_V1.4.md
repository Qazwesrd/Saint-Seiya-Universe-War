# Godot → Unity + URP 迁移评估（v1.4 唯一规格）

- 日期：2026-12-01
- 仓库：`Qazwesrd/Saint-Seiya-Universe-War`
- 评估基线分支：`main`
- 基线提交：`f06969e8a9bf257867d91174d254f2c4c8762c44`
- 本评估分支：`migration/unity-urp-v1.4-assessment`
- 目标规格：用户确认的《圣斗士宇宙战》完整项目文档 v1.4
- 结论：**建议迁移；采用并行新建 Unity 工程、保留 Godot 工程只读归档、分模块移植/重写。禁止原地把 Godot 工程改造成 Unity 工程。**

## 1. 迁移决策摘要

v1.4 已明确 Unity + URP + C#、ScriptableObject 数据驱动、JSON 本地多槽存档，以及 Android/iOS 横屏离线单机。现有仓库则是 Godot 4.4/GDScript 工程，项目设置、场景、AutoLoad、资源导入、导出与 CI 均绑定 Godot。

这不是一次简单的渲染器切换或脚本语法替换，而是一次**引擎级迁移**。现有逻辑与设计数据可以作为需求和行为参考；GDScript、Godot 场景节点、信号、资源路径、AutoLoad、导出预设不能直接作为 Unity 运行时资产。

推荐在本分支先完成迁移蓝图与资产盘点，再建立独立 Unity 工程目录。主分支与旧 Godot 工程在新工程达到可运行垂直切片前不删除、不覆盖。

## 2. 当前仓库实况（以基线提交为准）

| 检查项 | 核验结果 | 迁移意义 |
|---|---:|---|
| 仓库文件 | 151 | 工程规模仍可控，可逐项盘点 |
| Godot 项目 | `game/project.godot`，配置 Godot 4.4 / GL Compatibility | 入口、渲染与运行时配置需重建 |
| GDScript | 56 个位于 `game/scripts/`；仓库共 59 个 .gd | 需按 v1.4 C# 架构迁移/重写 |
| Godot 场景 | 16 个 .tscn | 场景需在 Unity 中重建，不做文件改名式迁移 |
| Python 工具 | 31 个 | 先评估后复用；Blender/Angelica 解析工具可继续作为离线资产管线 |
| JSON | 1 个 | 目前可直接检查的数据文件很少 |
| Unity ScriptableObject | 0 个 .asset/.assetmeta | 需要建立新的数据资产体系 |
| 3D 模型 | 0 个 GLB/GLTF/FBX/BLEND/OBJ/DAE | 当前仓库没有可直接迁移的模型文件 |
| 图片/贴图 | 0 个 PNG/JPG/WEBP/TGA/PSD | 当前仓库没有可直接迁移的贴图文件 |
| 音频 | 0 个 WAV/OGG/MP3/FLAC | 当前仓库没有可直接迁移的音频文件 |
| Godot 资源目录 | 已有角色、圣衣、敌人、环境、动画、VFX、UI 等目录 | 目前主要是目录/流程约定，不能视为资源已交付 |
| GitHub Actions | 3 个工作流 | 需要增加 Unity 验证与 Android 构建工作流，旧工作流只服务 Godot |

### 已检查的关键配置

- `game/project.godot` 的 feature 标记为 Godot 4.4 / GL Compatibility。
- 主菜单场景为 `res://scenes/main_menu.tscn`。
- 通过 AutoLoad 注册了 EventBus、SaveManager、ResourcePackManager、RPGState、SkillSystem、ArmorSystem、CampaignManager、CombatSessionManager 等服务。
- 旧项目的文档和工作流仍写明 Godot 4.4、Android 单平台、9 职业或 32 职业原型；这些与 v1.4 的引擎、平台和 146 职业范围不一致。
- 仓库中的美术目录、manifest、自动生成预览和 CI 检查不能证明有正式人物、圣衣、地图、动作或技能特效资产。基线提交中没有上述二进制美术资产。

## 3. v1.4 规格冻结（迁移时不得退回旧规格）

### 3.1 职业与特殊规则

- 总数固定为 **146 个职业**：71 个常规职业 + 71 个独立暗黑职业 + 鸿钧、萨图恩、柯罗诺斯、阿普斯 4 个特殊职业。
- 旧仓库 9/32/76 职业配置、旧文档的其他职业数量均不得覆盖 v1.4。
- 71 个暗黑职业是独立职业身份、模型方向、技能和成长，不得只用普通职业换色/换数值代替。
- 鸿钧是唯一规则豁免者；萨图恩、柯罗诺斯、阿普斯仍受世界内时空规则约束，且三者不设暗黑版本。
- ID 必须区分 `cronus_titan`（泰坦克洛诺斯）与 `chronos_time`（柯罗诺斯/时间神），阿普斯使用其 v1.4 专属身份，不得当作暗黑变体。
- 特殊职业各自遵守 v1.4 的独立技能/装备套组规则。

### 3.2 技术与平台

- Unity + URP + C#。
- ScriptableObject 用于可编辑、可校验的静态游戏定义；JSON 用于本地运行数据、存档与可移植配置。
- Android / iOS 横屏，离线单人动作 RPG；无服务器依赖、无联网授权、无 PVP。
- 多槽本地 JSON 存档；需有版本迁移、备份/恢复与数据完整性校验。
- 战斗操作包括 8 槽可配置技能轮盘、玩家自建连招；副本队伍规模遵守 `maxPartySize=-1` 的 v1.4 约定。
- 目录至少按 v1.4 分层：`Assets/Scripts/{Data,Combat,Cloth,Artifact,SoulArmor,GuardianStar,Combo,Shadow,SpecialGod,Party,Save,GM}`，并建立对应 Art、Resources、Scenes、Tests 等资产目录。

### 3.3 内容与美术

- 角色、暗黑职业、Boss、NPC、圣衣/星铠、场景、技能、动作、VFX、音效都必须有独立 ID、来源/授权、文件路径、版本、依赖和验收状态。
- 用户已确认星铠/装备图鉴扩充目标为 160 件；具体条目以 v1.4 及已确认装备清单为准，不能把目录数当作模型完成数。
- 原版 OL 只作玩法和体验参照；不得复制未获授权的客户端代码、模型、贴图、动作、音乐或 UI。优先使用自制或明确授权资源。
- 真实模型、骨骼、动作、部件挂点、碰撞、技能命中与场景可玩性均须在 Unity 实机中验证。


### 3.4 v1.4 战斗与篇章补充约束

- 战斗定位按 v1.4 的横版即时动作要求实现；不得退回回合制或只做数值结算。
- 每职业至少 8 个主动技能、4 个被动技能；技能采用状态机/数据驱动，具有施放、命中、冷却、资源消耗、取消/衔接和战斗反馈。
- 伤害与状态系统必须覆盖 v1.4 定义的物理/魔法伤害及各类伤害、受击硬直、击倒、挑空/浮空等控制反馈；具体枚举值以 v1.4 原文为准。
- 8 槽可配置技能轮盘与玩家自建连招属于核心操作系统，不是 UI 装饰项；连招编辑、保存、装备、释放和校验必须闭环。
- 暗黑职业按独立职业体系登记；可复用经过验证的基础骨架/通用动作技术，但不得将普通职业简单换色后作为暗黑职业。暗黑职业需替换其专属被动/职业资源并有独立技能和美术辨识度。
- 篇章推进顺序按 v1.4：银河竞技场 → 死亡皇后岛 → 仙女岛 → 圣域十二宫 → 亚特兰蒂斯 → 哈迪斯城 → 极乐净土 → 原创终章。
- 副本队伍规模字段遵守 `maxPartySize=-1`，不得误解为人数上限为 -1 人或擅自改成固定小队上限。

### 3.5 规格原文与名录完整性风险

当前可读取的仓库文件中没有完整 v1.4 规格原文，也没有 71 常规 + 71 暗黑 + 4 特殊职业的完整逐项名称/ID 名录。当前可确认的只有总数、特殊职业名称、特殊规则和少量 ID 区分。因此：

- 本评估不伪造其余职业名称、职业 ID、常规/暗黑映射或技能明细。
- M0 的第一项阻断任务是把用户已确认的 v1.4 原文和完整职业名录作为权威文件纳入仓库，并从原文生成 machine-readable roster。
- 在完整名录入库前，可以搭建不含猜测职业内容的 Unity 基础工程和 schema，但不得批量生成 146 个伪造职业资产，也不得把旧 32 职业目录当作完整名录。

## 4. 可复用资产与必须重建部分

| 旧仓库内容 | 处理策略 | 原因 |
|---|---|---|
| 职业/技能/装备/敌人/任务的 GDScript 字典 | 提取为中立 JSON/CSV 后校验，再导入 ScriptableObject | 数据语义可复用，GDScript 容器不能直接运行于 Unity |
| 战斗数值、状态机与 Boss 机制 | 作为行为规格，按 C# 重新实现并做回归测试 | 依赖 Godot 节点、信号、Physics API |
| RPGState、存档、背包、任务、成长系统 | 先定义 v1.4 DTO/Schema，再重写 C# 服务 | 需要可靠的版本化 JSON 多槽存档 |
| Godot .tscn 场景、HUD、碰撞节点 | 在 Unity Scene/Prefab/UI Toolkit 或 uGUI 中重建 | 节点树、序列化和输入系统不兼容 |
| AutoLoad 服务 | 映射为明确的 Bootstrap/DI/Service 生命周期 | 避免把全局单例机械复制成难测试架构 |
| Godot 项目设置与 Android 导出预设 | 不迁移；重新配置 Unity Player Settings、URP、Input System、Addressables/资源交付 | 平台构建链完全不同 |
| Python 资产流水线 | 逐个做独立性/许可/输入输出审查后复用 | Python 工具与引擎无关，但旧产物可能只是占位 |
| Angelica/OL 客户端只读盘点与解析工具 | 保留为隔离的本地研究工具；只处理用户合法取得的资源 | 不将原版专有资源上传公开仓库或混入发行包 |
| Godot 文档与旧数量/旧平台说明 | 标记为 legacy；新增 v1.4 权威文档 | 避免旧规格继续污染新工程 |

## 5. 主要风险与控制措施

1. **规格冲突风险**：旧 README、旧美术验收文档仍有 9、32、76 等旧职业数字。控制：v1.4 建立唯一 machine-readable roster，CI 检查总数、唯一 ID、暗黑职业独立性和四个特殊职业约束。
2. **数据语义丢失风险**：把 GDScript 字典直接转成 C# 类会遗漏字段或改变默认值。控制：先导出中立数据，保留原 ID，做字段映射表、差异报告和 JSON Schema 校验。
3. **战斗手感回归风险**：Godot CharacterBody/Physics/Signal 与 Unity CharacterController/Rigidbody/Input System 不等价。控制：先做天马座可玩垂直切片，再迁移其他职业；记录帧率、输入延迟、连招窗口、受击/霸体/闪避帧数据。
4. **美术缺口风险**：当前提交没有真实 3D 模型、贴图、音频。控制：不得将占位几何、自动生成清单或预览图标为正式资产；建立逐件资源验收。
5. **移动性能风险**：146 职业、160 件装备目标与移动端资源预算冲突。控制：URP 移动渲染配置、LOD、骨骼/材质共享、GPU instancing、对象池、分区加载、贴图压缩和热/内存实机测试。
6. **iOS 构建环境风险**：Windows CI 可承担 Android 构建；iOS 最终签名/打包需要 Apple 工具链与 macOS/Xcode 环境。控制：将 iOS 构建列为独立流水线，不虚报 Windows 已完成 iOS 构建。
7. **版权/来源风险**：OL 参考资产不得在未经授权情况下复制、公开或发行。控制：每个资产登记来源、许可和可发行状态；未授权时用原创替代。

## 6. 推荐迁移架构

建议 Unity 工程根目录为 `unity/`，旧 `game/` 暂时保留为 Godot legacy，不与新工程共享运行时目录。

建议目标结构：

```
unity/
  Assets/
    Art/
      Characters/
      Shadow/
      SpecialGod/
      Cloth/
      SoulArmor/
      Environments/
      Enemies/
      VFX/
      Audio/
      UI/
    Scenes/
      Bootstrap/
      Hub/
      Campaigns/
      Dungeons/
    Prefabs/
      Characters/
      Enemies/
      Equipment/
      UI/
    Resources/
      Data/
      Config/
    Scripts/
      Data/
      Combat/
      Cloth/
      Artifact/
      SoulArmor/
      GuardianStar/
      Combo/
      Shadow/
      SpecialGod/
      Party/
      Save/
      GM/
      Core/
      UI/
    Tests/
      EditMode/
      PlayMode/
  Packages/
  ProjectSettings/
docs/
  V1.4_SPEC.md
  MIGRATION_ASSESSMENT_GODOT_TO_UNITY_V1.4.md
  migration/
tools/
  migration/
```

工程基线应锁定一个 Unity 6 LTS 补丁版本及其随附 URP 版本，提交 `Packages/manifest.json` 与 `Packages/packages-lock.json`。不要混用不同 URP 大版本，也不要在迁移中途无计划升级引擎。

## 7. 分阶段执行计划与验收门槛

### M0 — 规格/仓库冻结与盘点（当前阶段）

- [x] 读取 main 基线提交、Godot 项目配置、README、架构、游戏设计、验收文档和工作流。
- [x] 统计源代码、场景、工具、数据和真实二进制美术资源。
- [x] 确认旧工程与 v1.4 的引擎、平台、职业规模冲突。
- [x] 在独立分支提交本迁移评估，不覆盖 main。
- [ ] 将 v1.4 完整文档及 146 职业权威 roster 放入仓库并校验（需要以用户已确认的原文为准，不能凭摘要补造缺失职业名称）。
- [ ] 输出旧字段 → v1.4 字段的逐项数据映射表。

**M0 完成标准：** v1.4 原文、roster、数据 schema 和资产来源清单齐备；本阶段不宣称迁移已完成。

### M1 — Unity 工程骨架与 CI

- 建立 `unity/` Unity 6 LTS + URP + C# 工程。
- 建立 v1.4 目录、程序集边界、Bootstrap、服务生命周期、输入系统、场景加载和日志。
- 添加 Android ARM64 构建与 Unity batchmode 验证。
- 加入 iOS 构建配置检查；真正签名/归档在 macOS/Xcode runner 验证。
- 旧 Godot 工作流标注 legacy，不让它冒充 Unity 验收。

**验收：** Unity Editor 能导入；batchmode compile/test 通过；Android ARM64 空白切片可构建并安装；无网络启动。

### M2 — 核心数据与存档

- 导入 146 职业权威 roster；检查 71+71+4、ID 唯一、暗黑独立、特殊职业规则。
- 建立职业、技能、圣衣/星铠、神器、守护星、敌人、Boss、任务、掉落、场景 ScriptableObject。
- 建立版本化 JSON DTO、多个存档槽、原子写入、备份/恢复和 schema migration。
- 将旧 GDScript 数据转为中立交换格式，生成逐字段差异报告。

**验收：** 146 职业无缺漏/重复；存档重启、升级、备份/恢复、损坏文件回退测试通过。

### M3 — 战斗垂直切片（天马座优先）

- 完成角色移动、镜头、锁定、普攻、技能轮盘、玩家自建连招、闪避、格挡、硬直、击飞、霸体和小宇宙。
- 完成一组普通敌人与一个具备阶段机制的 Boss。
- 加入真实骨骼动画、命中盒/受击盒、技能 VFX 与音效接口。
- 以魅族 21 Pro 为首要 Android 设备进行热量、内存、帧率和输入响应测量。

**验收：** 一段从主菜单进入战斗、完成连招/Boss 战、结算并保存的完整可玩流程。

### M4 — 职业、圣衣与成长规模化

- 按 71 常规 + 71 独立暗黑 + 4 特殊职业分批接入。
- 每个职业独立模型/轮廓/骨骼动作、技能定义和成长数据。
- 按已确认装备清单制作 160 件星铠/装备内容；部件、挂点、破损、修复、强化、觉醒、进阶和幻化真实接入。
- 鸿钧、萨图恩、柯罗诺斯、阿普斯执行独立特殊规则，不生成暗黑版本。

**验收：** 逐职业、逐装备模型/动画/技能/战斗与 UI 验收，不以目录登记代替完成。

### M5 — 场景、剧情、副本与离线世界

- 迁移并重建 v1.4 全部篇章地图、NPC、任务链、Boss、掉落和副本。
- 实现副本队伍规则（`maxPartySize=-1`）、离线伙伴与单机队伍行为。
- 接入场景资源分区加载、断网运行、存档恢复和容量统计。

**验收：** 每个篇章可进入、探索、接任务、战斗、完成、领奖和离线重启续玩。

### M6 — 移动端质量与最终验收

- Android ARM64 安装/升级/卸载/断网验收；iOS 在 macOS/Xcode 环境单独构建验证。
- 低/中/高画质、帧率、发热、内存、耗电、加载时间和崩溃测试。
- 逐项完成角色、装备、地图、动画、特效、音频、UI 和授权来源验收。
- 发布前检查无服务器依赖、无联网授权、无真实货币支付、无未授权原版资源。

**验收：** 所有 v1.4 清单项目有可复核证据；未完成项目明确保留未完成状态。

## 8. 当前阶段结论与下一步

**迁移可行，但不适合直接转换现有工程。** 当前代码量适合提取数据与玩法行为作为参考；现有 Godot 场景与脚本应保留为 legacy，不应继续扩张为最终主工程。真正的迁移工作量主要在 C# 运行时重写、场景/Prefab 重建、ScriptableObject 数据资产化、真实美术制作与 Android/iOS 验收。

下一项执行工作应是 M0 的权威规格入库与 roster/schema 盘点，随后进入 M1 建立 Unity 工程骨架。任何阶段都不得把 Unity 空工程、占位模型、自动生成目录或 CI 通过描述成完整游戏。

## 9. 参考

- Unity 6 系统要求（官方）：https://docs.unity3d.com/cn/current/Manual/system-requirements.html
- URP 兼容性与图形 API（官方）：https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/requirements
- URP 功能与平台支持（官方）：https://docs.unity.com/en-us/engine/6000.5/manual/render-pipelines/choose-a-render-pipeline/feature-comparison
- 仓库基线：https://github.com/Qazwesrd/Saint-Seiya-Universe-War/tree/f06969e8a9bf257867d91174d254f2c4c8762c44
