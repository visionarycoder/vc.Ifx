using System.Diagnostics.CodeAnalysis;
using Experimental.System.Messaging;
using System.Text;

namespace vc.Ifx.Messaging.Msmq;

internal interface IMsmqQueueClient
{
    Task SendAsync(string queuePath, SerializedMsmqMessage message, CancellationToken cancellationToken);

    Task<ReceivedMsmqMessage?> ReceiveAsync(string queuePath, TimeSpan receiveTimeout, CancellationToken cancellationToken);
}
