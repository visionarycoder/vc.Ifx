using Azure.Messaging.ServiceBus;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Reflection;

namespace vc.Ifx.Messaging.Azure.ServiceBus.UnitTests;

internal sealed class RecordingSdkServiceBusClient : ServiceBusClient
{
    public RecordingServiceBusSender Sender { get; } = new();

    public RecordingServiceBusProcessor QueueProcessor { get; } = new();

    public RecordingServiceBusProcessor TopicProcessor { get; } = new();

    public string? LastSenderEntityPath { get; private set; }

    public (string QueueName, ServiceBusProcessorOptions Options)? QueueProcessorRequest { get; private set; }

    public (string TopicName, string SubscriptionName, ServiceBusProcessorOptions Options)? TopicProcessorRequest { get; private set; }

    public override ServiceBusSender CreateSender(string queueOrTopicName)
    {
        LastSenderEntityPath = queueOrTopicName;
        return Sender;
    }

    public override ServiceBusProcessor CreateProcessor(string queueName, ServiceBusProcessorOptions options)
    {
        QueueProcessorRequest = (queueName, options);
        return QueueProcessor;
    }

    public override ServiceBusProcessor CreateProcessor(string topicName, string subscriptionName, ServiceBusProcessorOptions options)
    {
        TopicProcessorRequest = (topicName, subscriptionName, options);
        return TopicProcessor;
    }
}
