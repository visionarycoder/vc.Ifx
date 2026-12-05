using vc.Ifx.Roslyn.Analyzers.Rules;
using vc.Ifx.UnitTests.Roslyn.Analyzers.Legacy;

namespace vc.Ifx.UnitTests.Roslyn.Analyzers;

[TestClass]
public sealed class LayerDependencyAnalyzerTests
{
    [TestMethod]
    [DataRow("Client.Game.Maui", "Engine.Game.Service", 1)]
    [DataRow("Client.Game.Maui", "access.Game.Service", 1)]
    [DataRow("Client.Game.Maui", "Manager.Game.Service", 0)]
    [DataRow("Manager.Game.Service", "Engine.Game.Service|Access.Game.Service", 0)]
    [DataRow("Access.Game.Service", "Engine.Game.Service|Client.Game.Maui", 2)]
    [DataRow("Engine.Game.Service", "vc.Ifx|External.Library", 0)]
    [DataRow("Client.Game.Tests", "Engine.Game.Service", 0)]
    [DataRow("Ifx.Core", "Engine.Game.Service", 0)]
    [DataRow("Utility", "Engine.Game.Service", 0)]
    public async Task DirectProjectReferencesFollowTheLayerPolicy(string project, string references, int expected)
    {
        var diagnostics = await AnalyzerHarness.RunAsync("class Probe { }", new LayerDependencyAnalyzer(),
            assemblyName: project, globalSettings: new() { ["build_property.IfxDirectProjectReferences"] = references });

        Assert.AreEqual(expected, diagnostics.Length);
        Assert.IsTrue(diagnostics.All(diagnostic => diagnostic.Id == "VC3601"));
    }

    [TestMethod]
    [DataRow("class Probe { }", false, 0)]
    [DataRow("class Probe { public EngineType Value { get; } = new(); }", false, 1)]
    [DataRow("class Probe { public EngineType Value { get; } = new(); }", true, 1)]
    public async Task UsedAssemblyReferencesAreCheckedOnce(string source, bool alsoDirect, int expected)
    {
        const string engineName = "Engine.Game.Service";
        var reference = LegacyHarness.Reference(engineName, "public sealed class EngineType { }");
        var diagnostics = await AnalyzerHarness.RunAsync(source, new LayerDependencyAnalyzer(),
            assemblyName: "Client.Game.Maui", additionalReferences: [reference],
            globalSettings: alsoDirect ? new() { ["build_property.IfxDirectProjectReferences"] = engineName } : null);

        Assert.AreEqual(expected, diagnostics.Length);
        if (expected == 1)
            StringAssert.Contains(diagnostics[0].GetMessage(), engineName);
    }
}
