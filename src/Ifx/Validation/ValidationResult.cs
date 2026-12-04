using System.Collections.ObjectModel;

namespace vc.Ifx.Validation;

/// <summary>An immutable snapshot of validation failures.</summary>
public sealed class ValidationResult
{
    /// <summary>Initializes a result from a sequence of failures.</summary>
    /// <param name="failures">The failures to snapshot.</param>
    public ValidationResult(IEnumerable<ValidationFailure> failures)
    {
        ArgumentNullException.ThrowIfNull(failures);
        var snapshot = failures.ToArray();
        if (snapshot.Any(static failure => failure is null))
        {
            throw new ArgumentException("Failures cannot contain null entries.", nameof(failures));
        }

        Failures = Array.AsReadOnly(snapshot);
    }

    /// <summary>Gets a successful result.</summary>
    public static ValidationResult Success { get; } = new(Array.Empty<ValidationFailure>());

    /// <summary>Gets the immutable ordered failures.</summary>
    public IReadOnlyList<ValidationFailure> Failures { get; }

    /// <summary>Gets whether no rules failed.</summary>
    public bool IsValid => Failures.Count == 0;
}
