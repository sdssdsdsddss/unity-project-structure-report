using NUnit.Framework;
namespace Reusable.StructureReport.Tests
{
 public class StructureReportTests
 {
 [Test] public void TreeFiltersMeta(){StringAssert.DoesNotContain(".meta",StructureReport.AssetTree(new[]{"Assets/one.cs","Assets/one.cs.meta"},"Assets"));}
 [Test] public void CountsBlank(){Assert.AreEqual((3L,1L),StructureReport.CountLines(new[]{"a","", "  "}));}
 }
}
