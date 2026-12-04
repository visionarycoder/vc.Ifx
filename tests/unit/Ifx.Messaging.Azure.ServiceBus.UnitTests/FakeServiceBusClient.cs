using vc.Ifx.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus;

namespace vc.Ifx.Messaging.Azure.ServiceBus.UnitTests;

internal sealed class FakeServiceBusClient : IAzureServiceBusClient
{
    public FakeServiceBusSender Sender { get; } = new();

    public FakeServiceBusProcessor QueueProcessor { get; } = new();

    public FakeServiceBusProcessor TopicProcessor { get; } = new();

    public string? LastSenderEntityPath { get; private set; }

    public (string QueueName, ServiceBusProcessorOptions Options)? QueueProcessorRequest { get; private set; }

    public (string TopicName, string SubscriptionName, ServiceBusProcessorOptions Options)? TopicProcessorRequest { get; private set; }

    public IAzureServiceBusSender CreateSender(string entityPath)
    {
        LastSenderEntityPath = entityPath;
        return Sender;
    }

    public IAzureServiceBusProcessor CreateQueueProcessor(string queueName, ServiceBusProcessorOptions options)
    {
        QueueProcessorRequest = (queueName, options);
        return QueueProcessor;
    }

    public IAzureServiceBusProcessor CreateTopicProcessor(string topicName, string subscriptionName, ServiceBusProcessorOptions options)
    {
        TopicProcessorRequest = (topicName, subscriptionName, options);
        return TopicProcessor;
    }
}
