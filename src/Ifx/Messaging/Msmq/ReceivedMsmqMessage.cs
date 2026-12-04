using System.Text.Json;
using vc.Ifx.Messaging;

namespace vc.Ifx.Messaging.Msmq;

internal sealed record ReceivedMsmqMessage(string Body, string? CorrelationId, string Label);
