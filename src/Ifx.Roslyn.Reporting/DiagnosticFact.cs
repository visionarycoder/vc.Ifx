namespace vc.Ifx.Roslyn.Reporting;

/// <summary>A SARIF result, including unknown severities and explicit suppressions.</summary>
public sealed record DiagnosticFact(string RuleId, string Level, string Message, bool Suppressed,
    string? MetricName, string? MetricVersion, string? MeasuredValue, string? Threshold);
