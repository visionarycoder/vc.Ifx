using Azure.Messaging.ServiceBus;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Reflection;

namespace vc.Ifx.Messaging.Azure.ServiceBus.UnitTests;

internal sealed class RecordingProcessMessageEventArgs : ProcessMessageEventArgs
{
    public RecordingProcessMessageEventArgs(
        ServiceBusReceivedMessage message,
        ServiceBusReceiver receiver,
        CancellationToken cancellationToken = default)
        : base(message, receiver, cancellationToken)
    {
    }

    public int CompleteCalls { get; private set; }

    public int AbandonCalls { get; private set; }

    public int DeadLetterCalls { get; private set; }

    public override Task CompleteMessageAsync(
        ServiceBusReceivedMessage message,
        CancellationToken cancellationToken = default)
    {
        CompleteCalls++;
        return Task.CompletedTask;
    }

    public override Task AbandonMessageAsync(
        ServiceBusReceivedMessage message,
        IDictionary<string, object>? propertiesToModify = null,
        CancellationToken cancellationToken = default)
    {
        AbandonCalls++;
        return Task.CompletedTask;
    }

    public override Task DeadLetterMessageAsync(
        ServiceBusReceivedMessage message,
        string deadLetterReason,
        string deadLetterErrorDescription = null!,
        CancellationToken cancellationToken = default)
    {
        DeadLetterCalls++;
        return Task.CompletedTask;
    }
}
