namespace vc.Ifx.Querying;

/// <summary>A zero-based offset and a positive maximum result count.</summary>
public sealed record OffsetPageRequest
{
    public int Offset { get; }
    public int Size { get; }

    public OffsetPageRequest(int offset, int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        Offset = offset;
        Size = size;
    }
}
