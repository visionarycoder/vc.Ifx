namespace vc.Ifx.Roslyn.Reporting;

/// <summary>Independent diagnostic, coverage and source-analysis facts.</summary>
public sealed record PackageReport(string Package, string? SarifSha256, CoverageMeasure? Coverage,
    DiagnosticFact[] Diagnostics, SourceFact[] Sources, MethodMetric[] Methods);
