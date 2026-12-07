using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using vc.Ifx.Roslyn.Core;
using vc.Ifx.Roslyn.Analyzers.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace vc.Ifx.Roslyn.Analyzers.Rules;

/// <summary>
/// VC3700: Service project should not depend on other Service projects
/// Volatility-Based Decomposition: Services should depend on stable contracts, not volatile implementations
/// </summary>
public static class ServiceToServiceDependencyRule
{
    public static readonly DiagnosticDescriptor Rule = new(id: DiagnosticIds.ServiceToServiceDependencyRule, title: "Service project should not depend on other Service projects", messageFormat: "Service project '{0}' should not depend on Service project '{1}'. Services should depend on Contracts, not other Services.", category: "Architecture.Volatility", defaultSeverity: DiagnosticSeverity.Warning, isEnabledByDefault: true, description: "Service projects should depend on Contract interfaces, not on other Service implementations. This improves testability and reduces coupling.", helpLinkUri: "https://github.com/visionarycoder/vc.Ifx/blob/main/docs/roslyn/diagnostic-catalog.md#legacy-vbd-policy", customTags: WellKnownDiagnosticTags.CompilationEnd);

    public static void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(StartCompilation);
    }

    private static void StartCompilation(CompilationStartAnalysisContext context)
    {
        string assemblyName = context.Compilation.Assembly.Name;
        if (ProjectAnalyzer.GetProjectType(assemblyName) != ProjectType.Service)
            return;

        var declared = new ConcurrentDictionary<string, byte>(StringComparer.OrdinalIgnoreCase);
        context.RegisterSymbolAction(symbol => AnalyzeDeclaration(symbol, assemblyName, declared), SymbolKind.NamedType);
        context.RegisterCompilationEndAction(compilation => AnalyzeDirectReferences(compilation, assemblyName, declared));
    }

    private static void AnalyzeDeclaration(SymbolAnalysisContext context, string assemblyName, ConcurrentDictionary<string, byte> declared)
    {
        context.CancellationToken.ThrowIfCancellationRequested();
        var type = (INamedTypeSymbol)context.Symbol;
        foreach (var (source, dependency) in TypeDependencies.Enumerate(type, context.CancellationToken))
        {
            string? target = dependency.ContainingAssembly?.Name;
            if (target == null || !IsOtherService(assemblyName, target))
                continue;

            declared.TryAdd(target, 0);
            context.ReportDiagnostic(Diagnostic.Create(Rule, source.Locations[0], assemblyName, target));
            return;
        }
    }

    private static void AnalyzeDirectReferences(CompilationAnalysisContext context, string assemblyName, ConcurrentDictionary<string, byte> declared)
    {
        context.CancellationToken.ThrowIfCancellationRequested();
        if (!context.Options.AnalyzerConfigOptionsProvider.GlobalOptions.TryGetValue("build_property.IfxDirectProjectReferences", out var projects))
            return;

        var names = projects.Split(['|'], StringSplitOptions.RemoveEmptyEntries);
        foreach (string name in names.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(name => name, StringComparer.Ordinal))
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            if (IsOtherService(assemblyName, name) && !declared.ContainsKey(name))
                context.ReportDiagnostic(Diagnostic.Create(Rule, Location.None, assemblyName, name));
        }
    }

    private static bool IsOtherService(string assemblyName, string target) =>
        !string.Equals(assemblyName, target, StringComparison.OrdinalIgnoreCase) &&
        ProjectAnalyzer.GetProjectType(target) == ProjectType.Service;
}
