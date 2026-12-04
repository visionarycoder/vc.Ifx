namespace vc.Ifx.Roslyn.Reporting;

/// <summary>Source provenance and any explicit exclusion.</summary>
public sealed record SourceFact(string Path, string Sha256, string? Exclusion);
