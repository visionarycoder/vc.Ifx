using vc.Ifx.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus;

namespace vc.Ifx.Messaging.Azure.ServiceBus.UnitTests;

internal sealed class FakeServiceBusProcessor : IAzureServiceBusProcessor
{
    public Func<IAzureServiceBusReceivedMessageContext, CancellationToken, Task>? MessageHandler { get; set; }

    public Func<Exception, CancellationToken, Task>? ErrorHandler { get; set; }

    public List<FakeReceivedMessageContext> Contexts { get; } = [];

    public int StartCalls { get; private set; }

    public int StopCalls { get; private set; }

    public int DisposeCalls { get; private set; }

    public Task StartProcessingAsync(CancellationToken cancellationToken)
    {
        StartCalls++;
        return Task.CompletedTask;
    }

    public Task StopProcessingAsync(CancellationToken cancellationToken)
    {
        StopCalls++;
        return Task.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        DisposeCalls++;
        return ValueTask.CompletedTask;
    }

    public async Task RaiseMessageAsync(FakeReceivedMessageContext context, CancellationToken cancellationToken = default)
    {
        Contexts.Add(context);

        if (MessageHandler is not null)
        {
            await MessageHandler(context, cancellationToken).ConfigureAwait(false);
        }
    }
}
