using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Reusable.StructureReport
{
    /// <summary>生成与 Unity 无关的人可读结构报告。</summary>
    public static class StructureReport
    {
        private sealed class Node
        {
            public readonly SortedDictionary<string, Node> Children = new SortedDictionary<string, Node>(StringComparer.Ordinal);
            public bool File;
        }
        /// <summary>生成指定根目录的稳定排序、相对路径树，过滤隐藏段和 meta。</summary>
        /// <param name="paths">以 / 分隔的资产路径。</param>
        /// <param name="root">路径前缀，如 Assets。</param>
        /// <returns>缩进文本树。</returns>
        public static string AssetTree(IEnumerable<string> paths, string root)
        {
            if (root == null || paths == null) throw new ArgumentNullException();
            root = root.TrimEnd('/');
            var tree = new Node();
            foreach (var path in paths)
            {
                if (path == null || !path.StartsWith(root + "/", StringComparison.Ordinal)) continue;
                var segments = path.Substring(root.Length+1).Split('/');
                if (segments.Any(s => s.Length == 0 || s == "." || s == ".." || s.StartsWith(".", StringComparison.Ordinal)) ||
                    path.EndsWith(".meta", StringComparison.OrdinalIgnoreCase)) continue;
                var n = tree;
                foreach(var part in segments)
                {
                    if (!n.Children.TryGetValue(part, out var child)) n.Children.Add(part, child = new Node());
                    n = child;
                }
                n.File = true;
            }
            var sb = new StringBuilder(); sb.AppendLine(root + "/");
            Append(sb,tree,0);
            return sb.ToString();
        }
        private static void Append(StringBuilder sb, Node n, int depth)
        {
            foreach (var pair in n.Children)
            {
                sb.Append(' ', (depth+1)*2).Append(pair.Key);
                if (pair.Value.Children.Count > 0 || !pair.Value.File) sb.Append('/');
                sb.AppendLine();
                Append(sb, pair.Value, depth+1);
            }
        }
        public static (long total, long nonBlank) CountLines(IEnumerable<string> lines)
        {
            if (lines == null) throw new ArgumentNullException(nameof(lines));
            long total=0, nonBlank=0;
            foreach(var line in lines) { total++; if (!string.IsNullOrWhiteSpace(line)) nonBlank++; }
            return (total,nonBlank);
        }
        /// <summary>格式化层级中的单个物体状态。</summary>
        /// <param name="name">物体名称。</param>
        /// <param name="depth">非负缩进深度。</param>
        /// <param name="activeSelf">自身激活状态。</param>
        /// <param name="activeInHierarchy">层级有效激活状态。</param>
        /// <returns>一行缩进文本。</returns>
        public static string HierarchyLine(string name, int depth, bool activeSelf, bool activeInHierarchy)
        {
            if(depth<0) throw new ArgumentOutOfRangeException(nameof(depth));
            return new string(' ',depth*2) + (activeInHierarchy ? "" : activeSelf ? "[parent inactive] " : "[inactive] ") +
                (name ?? "").Replace("\r"," ").Replace("\n"," ");
        }
    }
}
