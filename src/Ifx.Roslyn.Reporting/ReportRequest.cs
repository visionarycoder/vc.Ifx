namespace vc.Ifx.Roslyn.Reporting;

/// <summary>Evidence supplied by a build/report host; null artifacts are explicitly unknown.</summary>
public sealed record ReportRequest(string Revision, string Scope, string[] ExpectedPackages,
    string? CoverageJson, PackageEvidence[] Packages);
