using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace vc.Ifx.UnitTests.Roslyn.Analyzers;

[TestClass]
public sealed class IfxFrameworkNamespaceTests
{
    [TestMethod]
    [DataRow("namespace vc.Ifx { class C { } }", "vc.Ifx.C", true)]
    [DataRow("namespace vc.Ifx.Security { class C { } }", "vc.Ifx.Security.C", true)]
    [DataRow("namespace vc.Ifxness { class C { } }", "vc.Ifxness.C", false)]
    [DataRow("namespace Other.Root { class C { } }", "Other.Root.C", false)]
    [DataRow("class C { }", "C", false)]
    public void ContainsMatchesOnlyTheFrameworkRootAndNestedNamespaces(string source, string metadataName, bool expected)
    {
        var tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.CSharp14));
        var compilation = CSharpCompilation.Create("FrameworkNamespaceTests", [tree], AnalyzerHarness.References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var classDeclaration = tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
        var symbol = compilation.GetSemanticModel(tree).GetDeclaredSymbol(classDeclaration);

        symbol.Should().NotBeNull();
        symbol!.ToDisplayString().Should().Be(metadataName);

        vc.Ifx.Roslyn.Analyzers.Rules.IfxFrameworkNamespace.Contains(symbol).Should().Be(expected);
    }

    [TestMethod]
    public void ContainsReturnsFalseForNull()
    {
        vc.Ifx.Roslyn.Analyzers.Rules.IfxFrameworkNamespace.Contains(null).Should().BeFalse();
    }
}
