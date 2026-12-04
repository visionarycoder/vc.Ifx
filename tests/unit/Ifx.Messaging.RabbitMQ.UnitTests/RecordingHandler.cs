using System.Text.Json;
using vc.Ifx.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace vc.Ifx.Messaging.RabbitMQ.UnitTests;

internal sealed class RecordingHandler<TMessage> : IMessageHandler<TMessage>
    where TMessage : IMessage
{
    private readonly Func<TMessage, Task>? callback;

    public RecordingHandler(Func<TMessage, Task>? callback = null)
    {
        this.callback = callback;
    }

    public List<TMessage> Messages { get; } = [];

    public int Attempts { get; private set; }

    public async Task HandleAsync(TMessage message, CancellationToken cancellationToken = default)
    {
        Attempts++;
        Messages.Add(message);

        if (callback is not null)
        {
            await callback(message).ConfigureAwait(false);
        }
    }
}
