using Azure;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using vc.Ifx.Messaging.Queue;

namespace vc.Ifx.UnitTests.Messaging.AzureQueues;

internal static class QueueFixture
{
    public static Response Raw => Mock.Of<Response>();

    public static AzureQueueStorageOptions Options(bool create = false, bool encode = true, int ttl = -1) => new()
    {
        QueueName = "work-items",
        ConnectionString = "UseDevelopmentStorage=true",
        CreateQueueIfNotExists = create,
        EncodeMessages = encode,
        MessageTimeToLiveSeconds = ttl,
        VisibilityTimeoutSeconds = 17,
        MaxMessagesToRetrieve = 7
    };

    public static AzureQueueStorageProvider Provider(QueueClient client, AzureQueueStorageOptions? options = null) =>
        new(options ?? Options(), NullLogger<AzureQueueStorageProvider>.Instance, client);
}
