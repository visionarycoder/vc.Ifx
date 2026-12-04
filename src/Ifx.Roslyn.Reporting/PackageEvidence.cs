namespace vc.Ifx.Roslyn.Reporting;

/// <summary>One package's compiler output and evaluated source inventory.</summary>
public sealed record PackageEvidence(string Package, string? SarifJson, SourceEvidence[]? Sources);
