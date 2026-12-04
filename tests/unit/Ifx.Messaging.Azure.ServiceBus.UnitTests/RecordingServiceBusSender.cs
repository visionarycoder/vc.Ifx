using Azure.Messaging.ServiceBus;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Reflection;

namespace vc.Ifx.Messaging.Azure.ServiceBus.UnitTests;

internal sealed class RecordingServiceBusSender : ServiceBusSender
{
    public List<ServiceBusMessage> SentMessages { get; } = [];

    public List<(ServiceBusMessage Message, DateTimeOffset ScheduledTime)> ScheduledMessages { get; } = [];

    public int DisposeCalls { get; private set; }

    public override Task SendMessageAsync(ServiceBusMessage message, CancellationToken cancellationToken = default)
    {
        SentMessages.Add(message);
        return Task.CompletedTask;
    }

    public override Task<long> ScheduleMessageAsync(
        ServiceBusMessage message,
        DateTimeOffset scheduledEnqueueTime,
        CancellationToken cancellationToken = default)
    {
        ScheduledMessages.Add((message, scheduledEnqueueTime));
        return Task.FromResult(42L);
    }

    public override ValueTask DisposeAsync()
    {
        DisposeCalls++;
        return ValueTask.CompletedTask;
    }
}
