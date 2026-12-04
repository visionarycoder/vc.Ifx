using Azure;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using vc.Ifx.Messaging.Queue;

namespace vc.Ifx.UnitTests.Messaging.AzureQueues;

internal sealed record QueueCall(string Operation, CancellationToken Token, string? Text = null, int? Count = null,
    TimeSpan? Visibility = null, TimeSpan? Lifetime = null, string? Id = null, string? Receipt = null);
