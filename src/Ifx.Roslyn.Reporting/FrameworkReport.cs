namespace vc.Ifx.Roslyn.Reporting;

/// <summary>A versioned report, without time-dependent or machine-dependent metadata.</summary>
public sealed record FrameworkReport(int SchemaVersion, string Revision, string Scope, string MetricPolicy,
    string? CoverageSha256, bool Passed, string[] Issues, PackageReport[] Packages);
