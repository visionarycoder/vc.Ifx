namespace vc.Ifx.Roslyn.Reporting;

/// <summary>Ordinary-method measurements; unavailable measurements remain null.</summary>
public sealed record MethodMetric(string Path, int StartLine, string Name, int? CyclomaticComplexity,
    int? NestingDepth, int? MethodLength, int ParameterCount, string Status);
