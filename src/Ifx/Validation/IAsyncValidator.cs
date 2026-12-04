namespace vc.Ifx.Validation;

/// <summary>Evaluates a value using an asynchronous, domain-neutral validation contract.</summary>
/// <typeparam name="T">The input type.</typeparam>
public interface IAsyncValidator<in T>
{
    /// <summary>Evaluates the value without changing the stored rule definitions.</summary>
    Task<ValidationResult> ValidateAsync(T value, CancellationToken cancellationToken = default);
}
