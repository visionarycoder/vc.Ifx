using System.Text.Json;
using vc.Ifx.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace vc.Ifx.Messaging.RabbitMQ.UnitTests;

internal sealed class FakeRabbitMqChannelFactory : IRabbitMqChannelFactory
{
    private readonly Queue<IRabbitMqChannel> channels = new();

    public int CreateCalls { get; private set; }

    public void Enqueue(IRabbitMqChannel channel)
    {
        channels.Enqueue(channel);
    }

    public Task<IRabbitMqChannel> CreateChannelAsync(CancellationToken cancellationToken = default)
    {
        CreateCalls++;
        return Task.FromResult(channels.Dequeue());
    }
}
