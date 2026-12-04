using Azure.Messaging.ServiceBus;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Reflection;

namespace vc.Ifx.Messaging.Azure.ServiceBus.UnitTests;

internal sealed class RecordingServiceBusProcessor : ServiceBusProcessor
{
    public List<RecordingProcessMessageEventArgs> MessageArgs { get; } = [];

    public int StartCalls { get; private set; }

    public int StopCalls { get; private set; }

    public override Task StartProcessingAsync(CancellationToken cancellationToken = default)
    {
        StartCalls++;
        return Task.CompletedTask;
    }

    public override Task StopProcessingAsync(CancellationToken cancellationToken = default)
    {
        StopCalls++;
        return Task.CompletedTask;
    }

}
