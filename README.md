# Unity Project Structure Report / 工程结构报告工具

Export readable asset trees, scene hierarchies, selected paths and script line counts.

从 Unity 编辑器导出资产树、层级、路径和脚本规模报告。

**Unity target:** 2022.3 LTS / Unity 6 · **C#** · **MIT**

## Quick start / 快速开始

1. In Unity, open Window → Package Manager → + → Install package from git URL. Paste:

   `https://github.com/sdssdsdsddss/unity-project-structure-report.git#v0.1.0`

   或下载 Release ZIP 后解压，选择 Add package from disk，选择根目录的 package.json。
2. In a test project use Tools → Structure Report → Assets Tree, save a text file, then try Active Scene Hierarchy. Expect relative paths or indented hierarchy and clipboard content.

打开一个有若干 Assets 和场景物体的测试工程。点击 Tools → Structure Report → Assets Tree，保存 TXT；再选择 Active Scene Hierarchy。预期导出相对路径和缩进层级，同时复制到剪贴板。

[API 使用手册（中文）](Documentation~/API.zh-CN.md) · [版本记录](CHANGELOG.md) · [MIT License](LICENSE)

> Validation status: standalone C# core tests passed; Unity Editor, rendering and sample Play mode have not yet been run. 以下为预期效果，不是 Unity 实机验证结果。

整合资产目录、场景树导出和脚本行数统计，提供纯文本工程报告工具，方便文档、团队交接、给 AI 提供结构上下文。不读取脚本内容到报告（行数统计只读取行数），不扫描 Library 或第三方包缓存。
## 安装
解压，从 Unity Package Manager → + → Add package from disk 选择 package.json。Unity 2022.3/6，纯 Editor 功能，无第三方依赖。
## 使用
Tools → Structure Report：Assets Tree / Selected Folder Tree / Selected Asset Paths / Active Scene Hierarchy / Selected Hierarchy / Script Line Count。选择范围，选择保存位置后导出 UTF-8 TXT 并复制到剪贴板。取消保存不写入。报告采用相对路径。资产树仅包含 AssetDatabase 已知文件，省略空目录；脚本统计为物理行及非空行（包含注释），不是实际代码行。手动选择自有文件夹避免资源目录包含商业或敏感文件；不要未经检查把报告对外共享。
## 对比
[UnityContextExporter](https://github.com/ShamanicArts/UnityContextExporter) 提供详细 JSON 上下文；本工具聚焦人可读短文本、资产路径、场景层级和脚本规模统计，不声称功能唯一。
## 验证
纯 C# 核心测试及 netstandard2.1 编译；Editor 菜单需实际 Unity 验收（未运行）。。

已实际执行：独立 .NET 8 测试 6/6 通过，netstandard2.1 编译 0 错误、0 警告。Unity 引擎相关 Editor/组件未编译或实际运行。

## License

MIT. See [LICENSE](LICENSE).

## Run Unity EditMode tests / Unity 测试

在目标 Unity 工程的 Packages/manifest.json 的根级别加入或扩展 `"testables": ["com.sdasd.project-structure-report"]`，然后打开 Window → General → Test Runner，切换 EditMode 并运行对应测试。需要安装 Unity Test Framework。
