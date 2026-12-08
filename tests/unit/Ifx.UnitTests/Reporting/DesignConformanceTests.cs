using System.Globalization;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using vc.Ifx.Roslyn.Generators;
using vc.Ifx.Roslyn.Reporting;
using vc.Ifx.UnitTests.Generators.Implementation;

namespace vc.Ifx.UnitTests.Reporting;

[TestClass]
public sealed class DesignConformanceTests
{
    private static readonly MetadataReference[] RuntimeReferences =
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
        .Select(p => MetadataReference.CreateFromFile(p)).ToArray();

    private static string[] Inspect(string source, string[] allowed)
    {
        CSharpCompilation target = CSharpCompilation.Create("Engine",
            [CSharpSyntaxTree.ParseText("namespace Pricing { public interface IPrice { int Get(); } public sealed class Price : IPrice { public int Get() => 1; public static int Value => 1; } }")],
            RuntimeReferences, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using MemoryStream image = new();
        Assert.IsTrue(target.Emit(image).Success);
        CSharpCompilation caller = CSharpCompilation.Create("Manager",
            [CSharpSyntaxTree.ParseText(source)],
            [.. RuntimeReferences, MetadataReference.CreateFromImage(image.ToArray())],
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        return DesignConformance.CheckCompilation(caller, "orders",
            new Dictionary<string, string> { ["Manager"] = "orders", ["Engine"] = "pricing" },
            allowed.ToHashSet(StringComparer.Ordinal));
    }

    [TestMethod]
    public void AllowsExplicitContract()
    {
        Assert.AreEqual(0, Inspect("class M { public int Run(Pricing.IPrice price) => price.Get(); }", ["Pricing.IPrice"]).Length);
    }

    [TestMethod]
    public void RejectsUnapprovedContract()
    {
        Assert.IsTrue(Inspect("class M { public int Run(Pricing.IPrice price) => price.Get(); }", []).Any(i => i.Contains("Forbidden component reference", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void RejectsConcreteConstructionAndAlias()
    {
        Assert.IsTrue(Inspect("using P = Pricing.Price; class M { public int Run() => new P().Get(); }", ["Pricing.IPrice"]).Any(i => i.Contains("Pricing.Price", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void RejectsStaticPropertyBypass()
    {
        Assert.IsTrue(Inspect("class M { public int Run() => Pricing.Price.Value; }", ["Pricing.IPrice"]).Any(i => i.Contains("Forbidden component reference", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void RejectsUnresolvedSymbols()
    {
        Assert.IsTrue(Inspect("class M { public int Run() => Unknown.Get(); }", []).Any(i => i.StartsWith("Unresolved compilation", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void RejectsDynamicDispatch()
    {
        Assert.IsTrue(Inspect("class M { public int Run(dynamic price) => price.Get(); }", []).Any(i => i.StartsWith("Dynamic dispatch", StringComparison.Ordinal)));
        Assert.IsTrue(Inspect("class M { private dynamic Price() => null; public int Run() => Price().Get(); }", []).Any(i => i.StartsWith("Dynamic dispatch", StringComparison.Ordinal)));
    }

    [TestMethod]
    [DoNotParallelize]
    [DataRow("Component.Contracts", "Catalog", "Component.Contracts", null)]
    [DataRow("SharedTechnical", "Catalog", "Component.Contracts", "Boundary type Catalog.Entry`1 is declared in SharedTechnical and is owned by Component.Contracts.")]
    [DataRow("SharedTechnical", "Technical", "Component.Contracts", null)]
    [DataRow("Component.Contracts", "Technical", "Component.Contracts", "Boundary type Catalog.Entry`1 is missing from its approved assembly Component.Contracts.")]
    [DataRow("SharedTechnical", "Catalog", "", null)]
    [DataRow("SharedTechnical", "Catalog", null, null)]
    public void DesignCommandReportsExactDeclarationOwnership(string assembly, string sourceNamespace,
        string? inventoryOwner, string? expectedIssue)
    {
        string source = Path.GetTempFileName();
        string requestPath = source + ".json";
        TextWriter originalOutput = Console.Out;
        using StringWriter output = new(CultureInfo.InvariantCulture);
        try
        {
            File.WriteAllText(source, $"namespace {sourceNamespace}; public partial class Entry<T> {{ }} public partial class Entry<T> {{ }}");
            Dictionary<string, object> request = new()
            {
                ["assembly"] = assembly,
                ["component"] = "component",
                ["assemblies"] = new Dictionary<string, string> { [assembly] = "component" },
                ["allowed_contracts"] = Array.Empty<string>(),
                ["allowed_data_types"] = Array.Empty<string>(),
                ["symbols"] = Array.Empty<string>(),
                ["language"] = "preview",
                ["sources"] = new[] { source },
                ["references"] = RuntimeReferences.Select(r => r.Display!).ToArray(),
                ["output_type"] = "Library",
                ["allow_unsafe"] = false,
                ["check_overflow"] = false,
            };
            bool checkOwnership = !string.IsNullOrEmpty(inventoryOwner);
            if (inventoryOwner is not null)
            {
                Dictionary<string, string> inventory = new();
                if (checkOwnership)
                    inventory.Add("Catalog.Entry`1", inventoryOwner);
                request["boundary_type_owners"] = inventory;
            }
            File.WriteAllText(requestPath, JsonSerializer.Serialize(request));

            Console.SetOut(output);
            int exitCode = global::vc.Ifx.Roslyn.Reporting.Program.Main(["--design", requestPath]);
            using JsonDocument result = JsonDocument.Parse(output.ToString());
            JsonElement report = result.RootElement;
            Assert.AreEqual(expectedIssue is null ? 0 : 1, exitCode);
            Assert.AreEqual(expectedIssue is null, report.GetProperty("passed").GetBoolean());
            Assert.AreEqual(checkOwnership, report.GetProperty("boundary_type_ownership_checked").GetBoolean());
            Assert.IsFalse(report.GetProperty("authorization_verified").GetBoolean());
            string?[] issues = report.GetProperty("issues").EnumerateArray().Select(issue => issue.GetString()).ToArray();
            CollectionAssert.AreEqual(expectedIssue is null ? Array.Empty<string>() : new[] { expectedIssue }, issues);
        }
        finally
        {
            Console.SetOut(originalOutput);
            File.Delete(requestPath);
            File.Delete(source);
        }
    }

    [TestMethod]
    public void ChecksActualGeneratorOutputAgainstApprovedContract()
    {
        CSharpCompilation target = CSharpCompilation.Create("Engine",
            [CSharpSyntaxTree.ParseText("namespace Pricing { public interface IPrice { int Get(); } }")],
            RuntimeReferences, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using MemoryStream image = new();
        Assert.IsTrue(target.Emit(image).Success);
        CSharpCompilation input = GeneratorHarness.Compilation("""
            using vc.Ifx.Roslyn.Generators.Attributes;
            [GenerateInterceptors("Fixture", typeof(Pricing.IPrice))]
            public class Marker { }
            """, name: "Manager").AddReferences(MetadataReference.CreateFromImage(image.ToArray()));
        GeneratorDriver driver = CSharpGeneratorDriver.Create([new InterceptorsGenerator().AsSourceGenerator()],
            parseOptions: GeneratorHarness.ParseOptions);
        driver = driver.RunGeneratorsAndUpdateCompilation(input, out Compilation output, out var diagnostics);
        Assert.IsFalse(diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error));
        Assert.IsTrue(driver.GetRunResult().GeneratedTrees.Length > 0);
        Dictionary<string, string> components = new() { ["Manager"] = "orders", ["Engine"] = "pricing" };
        Assert.AreEqual(0, DesignConformance.CheckCompilation((CSharpCompilation)output, "orders", components,
            new HashSet<string>(["Pricing.IPrice"], StringComparer.Ordinal)).Length);
        Assert.IsTrue(DesignConformance.CheckCompilation((CSharpCompilation)output, "orders", components,
            new HashSet<string>(StringComparer.Ordinal)).Any(i => i.Contains("Forbidden component reference", StringComparison.Ordinal)));
    }
}
