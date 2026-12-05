using System.Runtime.CompilerServices;
using vc.Ifx.Roslyn.Analyzers.Rules;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace vc.Ifx.UnitTests.Roslyn.Analyzers;

[TestClass]
public sealed class ProxyContractTemplateTests
{
    [TestMethod]
    [DataRow("Task<Response>", 0)]
    [DataRow("ValueTask<Response>", 0)]
    [DataRow("void", 1)]
    public async Task Signature_ShippedAttribute_AnalyzesTypedRequest(string returnType, int expected)
    {
        string source = $$"""
            using System.Threading;
            using System.Threading.Tasks;
            public sealed record Request(string Id);
            public sealed record Response(string Value);
            [vc.Ifx.Proxy.ProxyContract]
            public interface IComponent { {{returnType}} ExecuteAsync(Request request, CancellationToken cancellationToken); }
            """;
        var diagnostics = await AnalyzerHarness.RunAsync(source, new ProxyContractSignatureAnalyzer(),
            additionalReferences: [MetadataReference.CreateFromFile(typeof(vc.Ifx.Proxy.ProxyContractAttribute).Assembly.Location)]);
        diagnostics.Length.Should().Be(expected);
    }

    [TestMethod]
    public void Templates_StartingPoint_CompilesAgainstShippedRuntime()
    {
        string folder = Path.Combine(FindSolutionDirectory(), "templates/component");
        SyntaxTree[] trees = Directory.GetFiles(folder, "*.cs.txt")
            .Select(path => CSharpSyntaxTree.ParseText("global using System; global using System.Threading; global using System.Threading.Tasks;\n" + File.ReadAllText(path))).ToArray();
        var compilation = CSharpCompilation.Create("Template", trees,
            AnalyzerHarness.References.Add(MetadataReference.CreateFromFile(typeof(vc.Ifx.Proxy.ProxyContractAttribute).Assembly.Location)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        compilation.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).Should().BeEmpty();
    }

    [TestMethod]
    public void InterceptorPreferences_Defaults_AreOptIn()
    {
        new AvoidManualCachingAnalyzer().SupportedDiagnostics.Single().IsEnabledByDefault.Should().BeFalse();
        new AvoidManualRetryLoopAnalyzer().SupportedDiagnostics.Single().IsEnabledByDefault.Should().BeFalse();
        new AvoidManualJwtValidationAnalyzer().SupportedDiagnostics.Single().IsEnabledByDefault.Should().BeFalse();
    }

    private static string FindSolutionDirectory()
    {
        foreach (string startPath in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            for (DirectoryInfo? directory = new(startPath); directory is not null; directory = directory.Parent)
            {
                if (File.Exists(Path.Combine(directory.FullName, "vc.Ifx.slnx"))) return directory.FullName;
            }
        }

        throw new DirectoryNotFoundException("Could not locate vc.Ifx.slnx from the test working or application directory.");
    }
}
