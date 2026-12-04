namespace vc.Ifx.Roslyn.Reporting;

/// <summary>Exact instrumented counts. A zero denominator has no percentage.</summary>
public sealed record CoverageMeasure(long LinesCovered, long LinesTotal, long BranchesCovered,
    long BranchesTotal, decimal? LinePercent, decimal? BranchPercent, string Status);
