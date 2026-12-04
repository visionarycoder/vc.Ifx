using vc.Ifx.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus;

namespace vc.Ifx.Messaging.Azure.ServiceBus.UnitTests;

internal sealed class FakeServiceBusSender : IAzureServiceBusSender
{
    public List<ServiceBusMessage> SentMessages { get; } = [];

    public List<DateTimeOffset> ScheduledTimes { get; } = [];

    public Func<ServiceBusMessage, CancellationToken, Task>? SendBehavior { get; set; }

    public Func<ServiceBusMessage, DateTimeOffset, CancellationToken, Task>? ScheduleBehavior { get; set; }

    public int SendAttempts { get; private set; }

    public int ScheduleAttempts { get; private set; }

    public async Task SendMessageAsync(ServiceBusMessage message, CancellationToken cancellationToken)
    {
        SendAttempts++;
        SentMessages.Add(message);

        if (SendBehavior is not null)
        {
            await SendBehavior(message, cancellationToken).ConfigureAwait(false);
        }
    }

    public async Task ScheduleMessageAsync(ServiceBusMessage message, DateTimeOffset scheduledEnqueueTime, CancellationToken cancellationToken)
    {
        ScheduleAttempts++;
        SentMessages.Add(message);
        ScheduledTimes.Add(scheduledEnqueueTime);

        if (ScheduleBehavior is not null)
        {
            await ScheduleBehavior(message, scheduledEnqueueTime, cancellationToken).ConfigureAwait(false);
        }
    }

    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }
}
