using vc.Ifx.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus;

namespace vc.Ifx.Messaging.Azure.ServiceBus.UnitTests;

internal sealed class FakeReceivedMessageContext(BinaryData body) : IAzureServiceBusReceivedMessageContext
{
    public BinaryData Body { get; } = body;

    public string MessageId { get; init; } = Guid.NewGuid().ToString("D");

    public string? CorrelationId { get; init; }

    public int DeliveryCount { get; set; } = 1;

    public int CompleteCalls { get; private set; }

    public int AbandonCalls { get; private set; }

    public int DeadLetterCalls { get; private set; }

    public string? LastDeadLetterReason { get; private set; }

    public string? LastDeadLetterDescription { get; private set; }

    public Task CompleteMessageAsync(CancellationToken cancellationToken)
    {
        CompleteCalls++;
        return Task.CompletedTask;
    }

    public Task AbandonMessageAsync(CancellationToken cancellationToken)
    {
        AbandonCalls++;
        return Task.CompletedTask;
    }

    public Task DeadLetterMessageAsync(string reason, string? description, CancellationToken cancellationToken)
    {
        DeadLetterCalls++;
        LastDeadLetterReason = reason;
        LastDeadLetterDescription = description;
        return Task.CompletedTask;
    }
}
