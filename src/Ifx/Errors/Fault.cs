using vc.Ifx.Primitives;

namespace vc.Ifx.Errors;

/// <summary>
/// Describes a fault raised while performing an operation.
/// </summary>
/// <param name="Code">A stable, domain-specific fault code.</param>
/// <param name="Description">A human-readable description of the fault.</param>
public sealed record Fault(Code<Fault> Code, string Description)
{
    /// <summary>
    /// Initializes a fault from a string code.
    /// </summary>
    /// <param name="code">A stable code beginning with an uppercase letter or digit.</param>
    /// <param name="description">A human-readable description of the fault.</param>
    public Fault(string code, string description)
        : this(Code<Fault>.Create(code), description)
    {
    }
}
