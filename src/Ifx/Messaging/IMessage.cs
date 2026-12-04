namespace vc.Ifx.Messaging;

/// <summary>
/// Marker interface for all messages.
/// </summary>
public interface IMessage
{
    /// <summary>
    /// Gets the unique identifier for the message.
    /// </summary>
    string MessageId { get; }

    /// <summary>
    /// Gets the correlation identifier for tracking related messages.
    /// </summary>
    string? CorrelationId { get; }

    /// <summary>
    /// Gets the timestamp when the message was created.
    /// </summary>
    DateTimeOffset CreatedAt { get; }

}
