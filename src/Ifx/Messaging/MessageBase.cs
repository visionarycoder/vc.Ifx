namespace vc.Ifx.Messaging;

/// <summary>
/// Base implementation of <see cref="IMessage"/>.
/// </summary>
public abstract record MessageBase : IMessage
{
    /// <inheritdoc />
    public string MessageId { get; init; } = Guid.NewGuid().ToString();

    /// <inheritdoc />
    public string? CorrelationId { get; init; }

    /// <inheritdoc />
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
