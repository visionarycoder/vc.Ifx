namespace vc.Ifx.Validation;

/// <summary>Describes a failed validation rule without coupling callers to an evaluator.</summary>
/// <param name="Code">Stable, machine-readable failure identifier.</param>
/// <param name="Message">Human-readable explanation.</param>
/// <param name="MemberName">Optional path to the affected member.</param>
public sealed record ValidationFailure(string Code, string Message, string? MemberName = null);
