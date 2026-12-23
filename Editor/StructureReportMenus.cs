using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Reusable.StructureReport
{
    /// <summary>Unity Editor 的报告导出菜单入口。</summary>
    public static class StructureReportMenus
    {
        [MenuItem("Tools/Structure Report/Assets Tree")]
        private static void AllAssets() => ExportAssetTree("Assets");
        [MenuItem("Tools/Structure Report/Selected Folder Tree")]
        private static void SelectedAssets()
        {
            var root=SelectedFolder(); if(root!=null) ExportAssetTree(root);
        }
        [MenuItem("Tools/Structure Report/Selected Asset Paths")]
        private static void SelectedPaths() => Output("AssetPaths", string.Join("\n", Selection.objects.Select(AssetDatabase.GetAssetPath).Where(p=>!string.IsNullOrEmpty(p)).Distinct().OrderBy(p=>p,System.StringComparer.Ordinal)));
        [MenuItem("Tools/Structure Report/Active Scene Hierarchy")]
        private static void ActiveScene()
        {
            var scene=SceneManager.GetActiveScene();
            if(!scene.IsValid() || !scene.isLoaded) { Debug.LogWarning("No loaded active scene."); return; }
            var sb=new StringBuilder().AppendLine("Scene: "+scene.name);
            foreach(var root in scene.GetRootGameObjects()) Append(sb,root.transform,0);
            Output("SceneHierarchy", sb.ToString());
        }
        [MenuItem("Tools/Structure Report/Selected Hierarchy")]
        private static void SelectionTree()
        {
            var sb=new StringBuilder();
            foreach(var go in Selection.gameObjects.Where(g=>g.scene.IsValid() && !Selection.gameObjects.Any(other=>other!=g && g.transform.IsChildOf(other.transform))))
                Append(sb,go.transform,0);
            Output("SelectedHierarchy",sb.ToString());
        }
        [MenuItem("Tools/Structure Report/Script Line Count")]
        private static void ScriptLines()
        {
            var root=SelectedFolder(); if(root==null) return;
            long total=0, nonBlank=0; int files=0;
            var sb=new StringBuilder(); sb.AppendLine("Scope: "+root);
            foreach(var path in AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith(root+"/",System.StringComparison.Ordinal) && p.EndsWith(".cs",System.StringComparison.OrdinalIgnoreCase)).OrderBy(p=>p,System.StringComparer.Ordinal))
            {
                if(!File.Exists(path)) continue;
                try { var c=StructureReport.CountLines(File.ReadLines(path)); total+=c.total; nonBlank+=c.nonBlank; files++; sb.AppendLine($"{c.total}\t{c.nonBlank}\t{path}"); }
                catch(IOException e) { sb.AppendLine("Unreadable: "+path+" ("+e.Message+")"); }
            }
            sb.AppendLine($"Files: {files}; physical lines: {total}; nonblank: {nonBlank}");
            Output("ScriptLines",sb.ToString());
        }
        private static string SelectedFolder()
        {
            var path=AssetDatabase.GetAssetPath(Selection.activeObject);
            if(!string.IsNullOrEmpty(path) && !AssetDatabase.IsValidFolder(path)) path=Path.GetDirectoryName(path)?.Replace('\\','/');
            if(path=="Assets" || (path!=null && path.StartsWith("Assets/",System.StringComparison.Ordinal) && AssetDatabase.IsValidFolder(path))) return path;
            Debug.LogWarning("Select a folder or asset under Assets."); return null;
        }
        private static void ExportAssetTree(string root) => Output("AssetsTree",StructureReport.AssetTree(AssetDatabase.GetAllAssetPaths().Where(p=>!AssetDatabase.IsValidFolder(p)),root));
        private static void Append(StringBuilder sb,Transform t,int depth)
        {
            sb.AppendLine(StructureReport.HierarchyLine(t.name,depth,t.gameObject.activeSelf,t.gameObject.activeInHierarchy));
            for(int i=0;i<t.childCount;i++) Append(sb,t.GetChild(i),depth+1);
        }
        private static void Output(string name,string report)
        {
            if(string.IsNullOrEmpty(report)) { Debug.LogWarning("Nothing to export."); return; }
            var file=EditorUtility.SaveFilePanel("Export report","",name,"txt");
            if(string.IsNullOrEmpty(file)) return;
            File.WriteAllText(file,report,new UTF8Encoding(false)); EditorGUIUtility.systemCopyBuffer=report;
            Debug.Log("Report saved and copied: "+file);
        }
    }
}
