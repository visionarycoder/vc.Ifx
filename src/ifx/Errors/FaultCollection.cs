using System.Collections;

namespace vc.Ifx.Errors;

/// <summary>
/// Represents an immutable collection of <see cref="Fault"/> instances.
/// </summary>
public sealed class FaultCollection : IReadOnlyCollection<Fault>
{
    private readonly IReadOnlyList<Fault> items;

    /// <summary>
    /// Gets an empty immutable fault collection.
    /// </summary>
    public static FaultCollection Empty { get; } = new(Array.Empty<Fault>());

    /// <summary>
    /// Initializes a new instance of the <see cref="FaultCollection"/> class.
    /// </summary>
    /// <param name="faults">The faults to include in the collection.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="faults"/> is null.</exception>
    public FaultCollection(IEnumerable<Fault> faults)
    {
        ArgumentNullException.ThrowIfNull(faults);
        items = faults.ToArray();
    }

    /// <summary>
    /// Gets the number of faults.
    /// </summary>
    public int Count => items.Count;

    /// <summary>
    /// Gets a value indicating whether the collection contains any faults.
    /// </summary>
    public bool HasFaults => items.Count > 0;

    /// <inheritdoc />
    public IEnumerator<Fault> GetEnumerator() => items.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
