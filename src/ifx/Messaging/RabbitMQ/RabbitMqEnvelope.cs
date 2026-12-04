using System.Text.Json;
using vc.Ifx.Messaging;

namespace vc.Ifx.Messaging.RabbitMQ;

internal sealed class RabbitMqEnvelope<TMessage>
    where TMessage : IMessage
{
    public Guid MessageId { get; init; }

    public Guid? CorrelationId { get; init; }

    public DateTimeOffset EnqueuedAtUtc { get; init; }

    public TMessage? Message { get; init; }
}
