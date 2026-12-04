namespace vc.Ifx.Validation;

/// <summary>Composes validators in declaration order with no shared mutable evaluation state.</summary>
/// <typeparam name="T">The value type being validated.</typeparam>
public sealed class ValidationPipeline<T> : IValidator<T>
{
    private readonly IValidator<T>[] validators;

    /// <summary>Initializes a pipeline with an immutable validator sequence.</summary>
    /// <param name="validators">The validators to execute in order.</param>
    public ValidationPipeline(IEnumerable<IValidator<T>> validators)
    {
        ArgumentNullException.ThrowIfNull(validators);
        this.validators = validators.ToArray();
        if (this.validators.Any(static validator => validator is null))
        {
            throw new ArgumentException("Validators cannot contain null entries.", nameof(validators));
        }
    }

    /// <inheritdoc />
    public ValidationResult Validate(T value)
    {
        var failures = new List<ValidationFailure>();
        foreach (var validator in validators)
        {
            var result = validator.Validate(value);
            if (result is null)
            {
                throw new InvalidOperationException("A validator returned a null result.");
            }

            failures.AddRange(result.Failures);
        }

        return failures.Count == 0 ? ValidationResult.Success : new ValidationResult(failures);
    }
}
