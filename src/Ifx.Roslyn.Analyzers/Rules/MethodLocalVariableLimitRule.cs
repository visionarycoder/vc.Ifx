using vc.Ifx.Roslyn.Core;
using vc.Ifx.Roslyn.Analyzers.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace vc.Ifx.Roslyn.Analyzers.Rules;

public static class MethodLocalVariableLimitRule
{
    private const int MaxVariables = 10;

    public static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.Cq103TooManyLocals,
        title: "Method has too many local variables",
        messageFormat: "Method '{0}' declares {1} local variables (max allowed: {2})",
        category: "CodeQuality",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        helpLinkUri: "https://github.com/visionarycoder/vc.Ifx/blob/main/docs/roslyn/diagnostic-catalog.md#legacy-metrics-policy");

    public static void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.MethodDeclaration);
    }

    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        context.CancellationToken.ThrowIfCancellationRequested();
        var method = (MethodDeclarationSyntax)context.Node;

        var count = CodeQualityMetrics.CountLocalVariables(method);
        if (count <= MaxVariables)
            return;

        var diagnostic = Diagnostic.Create(Rule, method.Identifier.GetLocation(),
            method.Identifier.Text, count, MaxVariables);

        context.ReportDiagnostic(diagnostic);
    }
}
