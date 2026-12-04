namespace vc.Ifx.Validation;

/// <summary>Validates a value without prescribing domain-specific rules.</summary>
/// <typeparam name="T">The value type being validated.</typeparam>
public interface IValidator<in T>
{
    /// <summary>Evaluates the value and returns structured failures.</summary>
    /// <param name="value">Value to validate.</param>
    /// <returns>An immutable result snapshot.</returns>
    ValidationResult Validate(T value);
}
