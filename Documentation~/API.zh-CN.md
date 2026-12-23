# 工程结构报告工具 · API 使用手册

从 Unity 编辑器导出资产树、层级、路径和脚本规模报告。
## 公共接口

### `Editor/StructureReportMenus.cs`

`public static class StructureReportMenus`

Unity Editor 的报告导出菜单入口。


### `Runtime/StructureReport.cs`

`public static class StructureReport`

生成与 Unity 无关的人可读结构报告。


`public static string AssetTree(IEnumerable<string> paths, string root)`

生成指定根目录的稳定排序、相对路径树，过滤隐藏段和 meta。

- `paths`：以 / 分隔的资产路径。
- `root`：路径前缀，如 Assets。
- 返回：缩进文本树。

`public static string HierarchyLine(string name, int depth, bool activeSelf, bool activeInHierarchy)`

格式化层级中的单个物体状态。

- `name`：物体名称。
- `depth`：非负缩进深度。
- `activeSelf`：自身激活状态。
- `activeInHierarchy`：层级有效激活状态。
- 返回：一行缩进文本。

## 快速集成与预期结果
打开一个有若干 Assets 和场景物体的测试工程。点击 Tools → Structure Report → Assets Tree，保存 TXT；再选择 Active Scene Hierarchy。预期导出相对路径和缩进层级，同时复制到剪贴板。
## 生命周期与限制
详见主 README 的使用契约、参数单位及验证说明。所有示例预期值尚未在 Unity Editor 实机运行。
