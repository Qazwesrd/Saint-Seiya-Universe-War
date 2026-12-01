# Unity 免费工具与插件配置建议

原则：只采用 Unity 官方 Package Manager 中可核验的包，优先选择 Released 状态；不为“功能多”而堆插件。所有内容必须能随工程缓存后离线运行，不引入在线账号、云端服务、广告或付费运行时依赖。

## 已列入基础工程

| 包 | Package ID | 用途 | 状态 |
|---|---|---|---|
| Universal Render Pipeline | `com.unity.render-pipelines.universal` | Android/iOS 共用渲染管线 | 已写入 manifest，17.0.4 |
| Input System | `com.unity.inputsystem` | 触屏、手柄、键鼠输入抽象 | 已写入 manifest，1.14.2 |
| Test Framework | `com.unity.test-framework` | 战斗、存档和数据校验自动化测试 | 已写入 manifest，1.4.6 |

## 建议按阶段添加

| 优先级 | 包 | Package ID | 用途与边界 |
|---|---|---|---|
| 高 | Cinemachine | `com.unity.cinemachine` | 2.5D 横版镜头跟随、边界、震屏；不负责战斗逻辑 |
| 高 | Animation Rigging | `com.unity.animation.rigging` | 骨骼约束、瞄准/IK 辅助；必须控制移动端骨骼数量和更新开销 |
| 中 | Timeline | `com.unity.timeline` | 章节开场、BOSS 入场、剧情演出；不把整场战斗做成时间轴 |
| 中 | Addressables | `com.unity.addressables` | 本地资源分组、按需加载和资源包管理；禁用远程 Catalog/CDN，资源全部随包或本地数据包 |
| 中 | ProBuilder | `com.unity.probuilder` | 关卡灰盒和碰撞体快速搭建；仅用于开发，不作为最终美术模型 |
| 条件启用 | AI Navigation | `com.unity.ai.navigation` | 仅在确实需要 NavMesh 的 3D NPC 场景启用；横版战斗优先使用可控的 2.5D 移动/寻路，不强制引入 |
| 条件启用 | Adaptive Performance | `com.unity.adaptiveperformance` | 设备温控/性能档位适配；等真机性能测试后再决定 |

## 免费制作工具（不是 Unity 运行时插件）

- Blender：原创角色、圣衣、场景、骨骼与动画制作。
- Krita：概念设计、贴图绘制、UI 原画。
- Audacity：音效清理、剪辑与混音。
- Material Maker：程序化材质制作，可作为可选工具。

这些工具不应被打包进玩家安装包。导入任何第三方模型、贴图、音效或动作前，必须记录许可证、商用权限、修改权和再分发权限。

## 明确不安装

- Multiplayer、Netcode、在线服务、账号认证、Cloud Save。
- Ads、In-App Purchasing、广告聚合和付费 SDK。
- 需要运行时联网授权或从第三方服务器拉取核心资源的插件。
- 未经审查的整套“圣斗士 OL 资源包”或来源不明的模型/动作包。

## 版本控制规则

Unity Editor 固定为工程 `ProjectVersion.txt` 指定的 6000.0 LTS 补丁版本。URP 是与 Editor 配套的核心包；其余包在实际启用时，必须通过该 Editor 的 Package Manager 检查兼容状态并锁定解析出的版本，提交 `packages-lock.json`。不能把其他 Unity 大版本的包版本号直接照搬过来。
