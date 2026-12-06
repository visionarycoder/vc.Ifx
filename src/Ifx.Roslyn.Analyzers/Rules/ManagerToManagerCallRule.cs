using vc.Ifx.Roslyn.Analyzers.Helpers;
using vc.Ifx.Roslyn.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace vc.Ifx.Roslyn.Analyzers.Rules;

public static class ManagerToManagerCallRule
{
    public static readonly DiagnosticDescriptor Rule = new(DiagnosticIds.ManagerToManagerCallRule, "Managers cannot call other managers", "Manager '{0}' calls another manager directly", "Architecture", DiagnosticSeverity.Warning, isEnabledByDefault: true, helpLinkUri: "https://github.com/visionarycoder/vc.Ifx/blob/main/docs/roslyn/diagnostic-catalog.md#vbd-layer-dependencies");

    public static void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        Register(context);
    }

    internal static void Register(AnalysisContext context)
    {
        context.RegisterOperationAction(action => AnalyzeTarget(action, ((IInvocationOperation)action.Operation).TargetMethod), OperationKind.Invocation);
        context.RegisterOperationAction(action => AnalyzeTarget(action, ((IMethodReferenceOperation)action.Operation).Method), OperationKind.MethodReference);
    }

    private static void AnalyzeTarget(OperationAnalysisContext context, IMethodSymbol target)
    {
        context.CancellationToken.ThrowIfCancellationRequested();
        string source = context.Compilation.Assembly.Name;
        string destination = target.ContainingAssembly.Name;
        if (ProjectAnalyzer.GetLayer(source) != Layer.Manager || ProjectAnalyzer.GetProjectType(source) == ProjectType.Test
            || ProjectAnalyzer.GetLayer(destination) != Layer.Manager || ProjectAnalyzer.IsSameComponent(source, destination))
            return;

        context.ReportDiagnostic(Diagnostic.Create(Rule, context.Operation.Syntax.GetLocation(), source));
    }
}
