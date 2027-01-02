using vc.Ifx.Errors;

namespace vc.Ifx.Component;

/// <summary>
/// Base for a component contract response that returns a typed value.
/// </summary>
/// <typeparam name="T">The response value type.</typeparam>
public abstract class ComponentResponse<T> : ComponentResponse
{
    /// <summary>
    /// Initializes a response with an explicit outcome, value, and optional error and fault details.
    /// </summary>
    /// <param name="success">Whether the operation achieved its required outcome.</param>
    /// <param name="value">The value returned by the operation.</param>
    /// <param name="errorsCollection">Errors reported by the operation.</param>
    /// <param name="faultsCollection">Faults reported by the operation.</param>
    protected ComponentResponse(
        bool success,
        T? value,
        ErrorCollection? errorsCollection = null,
        FaultCollection? faultsCollection = null)
        : base(success, errorsCollection, faultsCollection)
    {
        Value = value;
    }

    /// <summary>
    /// Gets the value returned by the operation.
    /// </summary>
    public T? Value { get; }
}
