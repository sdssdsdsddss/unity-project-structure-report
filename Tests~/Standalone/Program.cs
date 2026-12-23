using Reusable.StructureReport;
using System;
static void Check(bool ok,string name){if(!ok)throw new Exception(name); Console.WriteLine("PASS "+name);}
var tree=StructureReport.AssetTree(new[]{"Assets/Z.cs","Assets/A/B.prefab","Assets/A/B.prefab","Assets/A/Q.meta","AssetsElse/o.cs","Assets/.cache/a.cs"},"Assets");
Check(tree.IndexOf("A/")<tree.IndexOf("Z.cs"),"sorted tree");
Check(tree.Contains("B.prefab")&&!tree.Contains("Q.meta")&&!tree.Contains("cache")&&!tree.Contains("o.cs"),"ignore invalid scope");
Check(tree.Split("B.prefab").Length==2,"dedup");
Check(StructureReport.AssetTree(new[]{"Assets/a/b.cs"},"Assets/a").Contains("b.cs"),"selected subtree");
Check(StructureReport.CountLines(new[]{"one",""," ","two"})==(4L,2L),"count physical/nonblank");
Check(StructureReport.HierarchyLine("x\ny",2,true,false)=="    [parent inactive] x y","inactive ancestor and sanitized name");
