using vc.Ifx.Roslyn.Core;

namespace vc.Ifx.UnitTests.Analyzers.Abstractions;

[TestClass]
public sealed class AbstractionsAssemblySmokeTests
{
    [TestMethod]
    public void PublishedTypesUseTheFrameworkNamespace()
    {
        Type[] markers =
        [
            typeof(GlobalConstants), typeof(ProjectType), typeof(MinimalEndpointGenerator),
            typeof(vc.Ifx.Roslyn.Analyzers.Rules.AvoidManualCachingAnalyzer),
            typeof(vc.Ifx.Roslyn.CodeFixes.Providers.Ifx1200NoAsyncVoidMethodCodeFixProvider)
        ];
        foreach (Type marker in markers)
        {
            marker.Assembly.GetExportedTypes().Should().OnlyContain(type =>
                type.Namespace == "vc.Ifx" || (type.Namespace != null && type.Namespace.StartsWith("vc.Ifx.", StringComparison.Ordinal)));
        }
    }

    [TestMethod]
    public void AbstractionsAssemblyLoadsAndExposesPublishedContracts()
    {
        var assembly = typeof(ProjectType).Assembly;

        assembly.GetName().Name.Should().Be("Ifx.Roslyn.Core");
        typeof(DiagnosticIds).Assembly.Should().BeSameAs(assembly);
        Enum.GetValues<ProjectType>().Should().Contain(ProjectType.Infrastructure);
        Enum.GetValues<Layer>().Should().Contain(Layer.Client);
        Enum.GetValues<VolatilityLevel>().Should().Contain(VolatilityLevel.VeryVolatile);
    }
}
