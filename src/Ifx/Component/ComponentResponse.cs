using vc.Ifx.Errors;

namespace vc.Ifx.Component;

/// <summary>
/// Represents the outcome of a component operation.
/// </summary>
/// <remarks>
/// <see cref="Success"/> describes whether the operation achieved its required outcome.
/// It is independent of the contents of <see cref="ErrorsCollection"/> and
/// <see cref="FaultsCollection"/>. A non-fatal fault may accompany success; a fault
/// that prevents the required outcome may accompany failure.
/// </remarks>
public class ComponentResponse
{
    /// <summary>
    /// Initializes a response with an explicit operation outcome and optional details.
    /// </summary>
    /// <param name="success">Whether the operation achieved its required outcome.</param>
    /// <param name="errorsCollection">Errors reported by the operation.</param>
    /// <param name="faultsCollection">Faults reported by the operation.</param>
    public ComponentResponse(
        bool success,
        ErrorCollection? errorsCollection = null,
        FaultCollection? faultsCollection = null)
    {
        Success = success;
        ErrorsCollection = errorsCollection ?? ErrorCollection.Empty;
        FaultsCollection = faultsCollection ?? FaultCollection.Empty;
    }

    /// <summary>
    /// Gets whether the operation achieved its required outcome.
    /// </summary>
    public bool Success { get; }

    /// <summary>
    /// Gets the errors reported by the operation.
    /// </summary>
    public ErrorCollection ErrorsCollection { get; }

    /// <summary>
    /// Gets the faults reported by the operation.
    /// </summary>
    public FaultCollection FaultsCollection { get; }
}
