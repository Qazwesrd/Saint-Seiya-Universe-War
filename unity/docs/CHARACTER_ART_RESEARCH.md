# 角色美术与游戏内呈现资料调查（首轮）

调查目标：为 Unity 6 + URP、Android/iOS 横屏离线动作 RPG 建立原创 3D 角色美术生产流程。首个视觉样板按项目计划采用天马座方向。此文档只记录可借鉴的技术流程、画面观察点和许可边界，不代表已获得任何原作游戏资源授权。

## 结论摘要

1. 找到可用的 Unity URP 动漫着色器代码与官方 Toon Shader 项目。
2. 找到公开的《Saint Seiya Online》社区圣衣等级/职业截图索引，可作历史外观研究；论坛帖发表于 2013 年，部分图片需要登录，不能作为准确、完整的现行资源清单。
3. 找到公开 GitHub 项目，声称可解析《Saint Seiya Online》客户端资源并渲染角色模型。该项目涉及第三方商业游戏客户端资产提取；本项目不复制、不提交、不打包任何提取出的模型、贴图、动作、音乐、文本或其他受保护内容。仅记录其技术路线作为研究线索。
4. 当前已生成两张天马座方向的视觉概念图：一张全身角色场景展示，一张角色选择界面视觉稿。它们是 2D 图像参考，不是可直接导入 Unity 的 3D 模型、骨骼、贴图或可运行游戏截图。

## GitHub 资料

### 1. Unity Technologies — Unity Toon Shader
- URL: https://github.com/Unity-Technologies/com.unity.toonshader
- 价值：官方 Toon Shader；支持 Built-in、URP、HDRP，包含色阶阴影、轮廓、MatCap、高光等动漫渲染能力。
- 使用建议：列为首选评估对象。安装前在本工程 Unity Editor（6000.0.86f1）对应 Package Manager 中核对实际可用版本、URP 支持矩阵和依赖。不要直接从 master 复制未经验证的依赖。
- 许可：仓库代码为 Unity Companion License；Samples 中的 Unity-chan 资产另受 Unity-Chan License 约束，必须分别遵守。

### 2. yuanqiubai — Custom-Shader
- URL: https://github.com/yuanqiubai/Custom-Shader
- 价值：包含动漫角色 shader、分段阴影、轮廓、头发高光和 VFX Trail/Clash 等 Shader Graph/HLSL 示例。
- 许可：仓库标注 MIT。
- 兼容性警告：README 明确要求 Unity 6.1（6000.1）或更新版本、URP 17.1+；当前项目基线为 Unity 6000.0 / URP 17.0.4，因此暂不直接导入。后续若升级 Editor/URP，需重新评估并做 Android ARM64 性能测试。

### 3. diegochagas — games-extractor
- URL: https://github.com/diegochagas/games-extractor
- 价值：公开仓库说明其 Angelica 分支针对 Saint Seiya Online / Perfect World Angelica 客户端，包含 PCK 解包、纹理索引、文本整理和 Blender 角色 T-pose 渲染流程。
- 风险与边界：此工具的目的包含提取第三方游戏客户端资源。本项目不得把提取的商业游戏模型、贴图、动画、音频或文本作为自有游戏资产。只有在合法授权和许可明确时才可使用相关素材；默认只借鉴通用流程概念，不执行客户端资源提取。

## 社区与论坛资料

### Saint Seiya Online Forum — Bronze armor
- URL: https://seiya.forumotion.com/t75-saint-seiya-online-bronze-armor
- 帖子时间：2013 年。
- 可用信息：讨论青铜圣衣等级、天马座等职业归属，属于社区整理资料；部分图片需要登录查看，内容可能不完整或有玩家标注错误。
- 使用建议：仅作历史视觉与分类交叉参考，不将论坛图直接描摹成最终模型，不将用户转载图片视为已授权资产。

## 建议美术流程

1. 角色设计基准：明确职业身份、星座符号、圣衣结构分件、颜色、武器/饰件和无披风约束。
2. 生成角色视觉参考：全身正面/背面/侧面，统一身材比例和圣衣分件；另做脸部、胸甲、肩甲、腰甲、护臂、胫甲细节。
3. Blender 建模：先人体基础网格，再分件圣衣；保持肩、肘、腕、髋、膝、踝活动范围，避免护甲穿插。
4. UV/材质：金属、布料、皮革、宝石分材质；制作 Base Color、Normal、Metallic/Smoothness、AO，按 URP 移动端预算控制贴图数量。
5. Rigging：使用骨骼蒙皮和必要的 corrective shape keys；圣衣部件可采用骨骼绑定/独立刚性件，不依赖高成本实时布料模拟。
6. 动作：待角色拓扑和骨骼确认后再做 Idle、移动、闪避、受击、连招和技能动作；自动 Rig 只适合原型，不能替代动作验收。
7. Unity 集成：导入 FBX/贴图，使用经验证的 URP Toon 材质；制作 Prefab、Animator Controller、Avatar Mask、碰撞体和技能挂点。
8. 移动端验收：在 Meizu 21 Pro 上检查轮廓、金属高光、透明特效、骨骼数、Draw Calls、贴图内存、帧率和发热。

## 现有连接器/插件分工

- GitHub：检索代码、许可证、提交工程和记录来源。
- Edge Skills：辅助建立图像转 3D 的流程清单；该技能只提供指导，不会替代真正的建模和拓扑清理。
- Image generation：生成原创角色视觉参考，不输出可直接运行的 FBX/GLB。
- Remote Desktop Commander：后续可在本机检查 Blender/Unity 安装、执行导入与构建验证（须连接设备）。
- Figma/Canva：适合角色展示板、UI 视觉稿和素材整理；不作为 3D 建模工具。Figma 图像生成可能消耗 AI credits，本轮未使用。
- CapCut/Descript/HeyGen：适合后续宣传视频、剧情预览、配音或过场内容，不是当前角色模型生产的必需依赖。

## 本轮视觉成果边界

已生成角色全身展示图与角色选择界面视觉稿。它们用于确定方向和后续建模沟通，不是正式游戏资产。要成为真实可控的游戏角色，仍须完成 Blender 网格、UV、贴图、骨骼、蒙皮、动作、Unity 材质、Prefab、碰撞和真机验收。
