# Angelica 工具源码核验记录

- 日期：2026-12-01
- 被核验仓库：`diegochagas/games-extractor`
- 核验范围：公开 README 与 Angelica 解析/渲染脚本静态阅读；未执行工具，未读取用户客户端。
- 目的：判断它能否直接提供可导入 Unity 的完整角色模型、骨架与动作。

## 1. 结论

**它可作为 Angelica 网格解析和角色 T Pose 预览的技术参考，但目前不能被认定为完整的 Angelica → FBX/GLB 动画角色导出器。**

项目 README 将 Angelica 管线描述为 PCK 解包、纹理 PNG 转换、文本/索引整理和 Blender 角色正/侧/背 T Pose 渲染。其 Angelica README 的 Not done 部分明确写明：`.bon` skeletons 和 `.stck` animations are not applied，渲染是 bind pose。也就是说，不能把它的预览图等同于带骨骼蒙皮和可播放动作的完整角色资产。

## 2. 已从源码确认的内容

### 2.1 客户端适配范围

`angelica/README.md` 标注其工作环境为：
- Seiya Reborn client，路径示例 `C:\Seiya\element`
- build 290
- Blender 4.2 LTS
- Python 3，依赖 Pillow、numpy；媒体索引需要 ffprobe；Word 文档流程需要 Node + docx

这是特定客户端构建的实现说明。目标客户端若不是同一资源格式/构建，必须先验证文件头、索引结构、PCK 键值、模型版本和目录布局；不可直接套用固定常量。

### 2.2 PCK 读取器

`angelica/pck.py`：
- 识别 Angelica PCK v2.0.2 结构。
- 从容器尾部读取目录表偏移、版本和条目数量。
- 使用仓库中写明的两个固定 XOR key 读取目录表。
- 支持配套 `.pkx` 文件跨越大容器偏移的读取。
- 条目内容在压缩时通过 zlib 解压。

注意：这些键值和布局是该项目针对其目标客户端的实现，不是所有 Angelica 游戏的通用保证。只有文件格式和客户端版本确认匹配时才可考虑使用。此记录不提供绕过加密/访问控制的方法。

### 2.3 SKI 网格解析器

`angelica/render/ski.py`：
- 识别 `MOXBIKSA` magic 和版本 101。
- 读取骨骼名称、纹理名、材质块和网格。
- 网格顶点记录包含位置、权重、4 个骨骼索引、法线、UV；并读取索引和切线数据。
- 解析结果包括 positions、normals、uvs、weights、bones、indices。

这表明脚本掌握了构建网格所需的部分底层数据，但**读取骨骼名称和顶点骨骼索引，不等于已经构建骨架层级并完成蒙皮权重绑定**。

### 2.4 SMD 描述符解析器

`angelica/render/smd.py`：
- 识别 `MOXBDMSA`。
- 读取版本、SKI 部件数量、动作数量、骨架文件名、SKI 文件名和动作目录/条目描述。
- 文件注释明确指出当前渲染只需要骨架和网格名称。

该脚本目前没有将骨架层级和动作曲线应用到 Blender 角色。

### 2.5 Blender 渲染器

`angelica/render/blender_render.py`：
- 读取 SKI 网格和纹理，转换坐标系，校正三角面绕序和法线。
- 创建静态 Blender Mesh 与材质。
- 将多个部件合并用于预览，输出正面、侧面、背面 T Pose 图。
- 其用途是渲染检查图库，而非导出完整动画角色。

## 3. 许可证与来源核验

本轮通过仓库根目录读取 `LICENSE` 未找到该文件（GitHub Contents API 返回 404）。这不等于已证明仓库中所有文件均无许可证或不可用，但在确认明确许可证之前，不能把其代码复制进本项目或重新分发。后续若要复用代码，先检查仓库是否有其他许可证声明、文件头版权说明、依赖许可证及作者许可。

## 4. 对本项目的实际影响

需要把目标拆成三个层次：

1. **资源识别/目录与纹理预览**：该工具已有较多可参考实现。
2. **网格几何恢复**：SKI parser 暴露顶点、UV、法线、骨骼索引和权重，可研究如何在独立、获准的测试数据上构建 Blender Mesh。
3. **完整角色恢复**：仍缺少 BON 骨架层级解析、STCK 动作解码、动作时间采样、骨骼矩阵/坐标变换、蒙皮验证、FBX 导出与 Unity Animator 验收。这是单独的研发任务，不能假定已解决。

### 重要验证点

- BON 是否包含完整骨骼父子关系、bind/inverse-bind pose、局部变换及骨骼 ID 映射。
- SKI 的 4 个 bone indices 如何映射到 BON 中的骨骼顺序；权重是否需要归一化。
- STCK 是否包含关键帧时间、位置/旋转/缩放曲线、插值类型和动作根运动。
- SMD 动作表是否能正确定位 STCK 文件，是否有性别、职业、圣衣套装等动作变体。
- 引擎左手系 Y-up、角色朝向 +Z 与 Blender/Unity 坐标转换必须统一，不能仅按静态渲染脚本的坐标变换推断动画矩阵转换。
- 部件圣衣是否与身体共享同一骨架，装备替换是否包含独立骨架或额外挂点。

## 5. 推荐推进顺序

1. 先用可自由使用、可再分发的测试模型验证 Blender → FBX → Unity 的导入流程。
2. 用户客户端到达后，仅做版本和文件格式识别；确认适配后再决定是否对可合法读取的资源进行本地研究。
3. 如果实际客户端确实包含相同格式，先完成只读 PCK/索引与 SKI/SMD 元数据盘点。
4. 单独研究 BON 解析与骨架层级构建；通过骨骼可视化和 bind pose 对齐测试。
5. 再研究 STCK 动作解码；先在 Blender 中播放验证，再导出 FBX。
6. 最后导入 Unity，验证 Avatar/Generic Rig、Animator、动作切换、装备部件和 Android 性能。

若格式不匹配、文件受访问控制保护、许可不明确或脚本来源无法验证，应停止该路径并转为原创/明确授权模型流程。

## 6. 参考

- https://github.com/diegochagas/games-extractor
- https://github.com/diegochagas/games-extractor/tree/main/angelica
- https://github.com/Unity-Technologies/com.unity.toonshader
- Unity FBX Rig 文档：https://docs.unity.cn/6000.0/Documentation/Manual/FBXImporter-Rig.html
