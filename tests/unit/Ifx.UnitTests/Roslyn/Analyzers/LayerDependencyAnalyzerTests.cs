using vc.Ifx.Roslyn.Analyzers.Rules;
using vc.Ifx.UnitTests.Roslyn.Analyzers.Legacy;

namespace vc.Ifx.UnitTests.Roslyn.Analyzers;

[TestClass]
public sealed class LayerDependencyAnalyzerTests
{
    [TestMethod]
    [DataRow("Client.Game.Maui", "Engine.Game.Service", 1)]
    [DataRow("Client.Game.Maui", "access.Game.Service", 1)]
    [DataRow("Client.Game.Maui", "Manager.Game.Service|vc.Ifx", 0)]
    [DataRow("Manager.Game.Service", "Engine.Game.Service|Access.Game.Service", 0)]
    [DataRow("Access.Game.Service", "Engine.Game.Service|Client.Game.Maui", 2)]
    [DataRow("Engine.Game.Service", "vc.Ifx|External.Library", 0)]
    [DataRow("Engine.Game.Round.Service", "Engine.Game.Round.Contract|engine.game.round.orm", 0)]
    [DataRow("Engine.Game.Round.Service", "Engine.Game.Scoring.Contract", 1)]
    [DataRow("Engine.Game.Round.Service", "Engine.Game.Round.Policy.Contract", 1)]
    [DataRow("Access.Game.Service", "Access.Prefs.Contract", 1)]
    [DataRow("Client.Game.Maui", "Client.Game.WebApi", 1)]
    [DataRow("Manager.Game.Service", "Manager.Prefs.Contract", 0)]
    [DataRow("Manager.Game.Service", "Manager.Prefs.Service", 1)]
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
    [DataRow("Manager.Game.Service", "Manager.Prefs.Contract", "Receipt Run(RemoteManager manager) => manager.Read();", 1)]
    [DataRow("Manager.Game.Service", "Manager.Prefs.Contract", "System.Func<Receipt> Run(RemoteManager manager) => manager.Read;", 1)]
    [DataRow("Manager.Game.Service", "Manager.Prefs.Contract", "void Run(System.Action<Receipt> publish, Receipt receipt) => publish(receipt);", 0)]
    [DataRow("Manager.Game.Service", "Manager.Game.Contract", "Receipt Run(RemoteManager manager) => manager.Read();", 0)]
    [DataRow("Manager.Game.Tests", "Manager.Prefs.Contract", "Receipt Run(RemoteManager manager) => manager.Read();", 0)]
    public async Task PackagedAnalyzerDistinguishesManagerCallsFromContractUse(string project, string referencedAssembly, string operation, int expected)
    {
        var reference = LegacyHarness.Reference(referencedAssembly, "public interface RemoteManager { Receipt Read(); } public sealed class Receipt { }");
        var diagnostics = await AnalyzerHarness.RunAsync("class Probe { " + operation + " }", new LayerDependencyAnalyzer(),
            assemblyName: project, additionalReferences: [reference]);

        Assert.AreEqual(expected, diagnostics.Length);
        Assert.IsTrue(diagnostics.All(diagnostic => diagnostic.Id == "VC3201"));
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
