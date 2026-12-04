namespace vc.Ifx.Roslyn.Reporting;

/// <summary>A repository-relative source and the symbols used by its compilation.</summary>
public sealed record SourceEvidence(string Path, string Text, string[] Symbols);
