using System;
using System.Collections.Immutable;
using System.Linq;
using vc.Ifx.Roslyn.Analyzers.Helpers;
using vc.Ifx.Roslyn.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace vc.Ifx.Roslyn.Analyzers.Rules;

/// <summary>
/// Checks direct project references and used assemblies against the VBD layer policy.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class LayerDependencyAnalyzer : DiagnosticAnalyzer
{
    private const string ProjectReferencesOption = "build_property.IfxDirectProjectReferences";

    public static readonly DiagnosticDescriptor Rule = new(
        DiagnosticIds.InvalidLayerDependencyRule,
        "Invalid layer dependency",
        "{0} layer project '{1}' cannot depend on {2} layer project '{3}'",
        "Architecture.Layers",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Clients depend on Managers. Managers depend on Engines and Accessors. Engines depend on Accessors.",
        helpLinkUri: "https://github.com/visionarycoder/vc.Ifx/blob/main/docs/roslyn/diagnostic-catalog.md#vbd-layer-dependencies",
        customTags: WellKnownDiagnosticTags.CompilationEnd);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule, ManagerToManagerCallRule.Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationAction(AnalyzeCompilation);
        ManagerToManagerCallRule.Register(context);
    }

    private static void AnalyzeCompilation(CompilationAnalysisContext context)
    {
        context.CancellationToken.ThrowIfCancellationRequested();
        var compilation = context.Compilation;
        var assemblyName = compilation.Assembly.Name;
        var currentLayer = ProjectAnalyzer.GetLayer(assemblyName);
        if (currentLayer is Layer.Unknown or Layer.Infrastructure || ProjectAnalyzer.GetProjectType(assemblyName) == ProjectType.Test)
            return;

        var names = compilation.GetUsedAssemblyReferences(context.CancellationToken)
            .Select(compilation.GetAssemblyOrModuleSymbol).OfType<IAssemblySymbol>().Select(symbol => symbol.Name);
        if (context.Options.AnalyzerConfigOptionsProvider.GlobalOptions.TryGetValue(ProjectReferencesOption, out var projects))
            names = names.Concat(projects.Split(['|'], StringSplitOptions.RemoveEmptyEntries));

        foreach (var name in names.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(name => name, StringComparer.Ordinal))
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            var referencedLayer = ProjectAnalyzer.GetLayer(name);
            if (referencedLayer == Layer.Unknown || ProjectAnalyzer.IsComponentDependencyAllowed(assemblyName, currentLayer, name, referencedLayer))
                continue;

            context.ReportDiagnostic(Diagnostic.Create(Rule, Location.None, currentLayer, assemblyName, referencedLayer, name));
        }
    }
}
