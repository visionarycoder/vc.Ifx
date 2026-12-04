---
title: "vc.Ifx.Messaging"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Messaging

The `Ifx` package includes [IMessageBus](IMessageBus.cs), [IMessagePublisher](IMessagePublisher.cs), [IMessageConsumer](IMessageConsumer.cs) and [IMessageHandler<T>](IMessageHandler.cs). Import `vc.Ifx.Messaging` for the contracts and the provider namespace for registration.

| Provider | Registration | Use |
| --- | --- | --- |
| [Channels](Channels/README.md) | `AddChannelMessaging` | In-process delivery |
| [Kafka](Kafka/KafkaServiceCollectionExtensions.cs) | `AddKafkaMessaging` | Kafka transport |
| [RabbitMQ](RabbitMQ/README.md) | `AddRabbitMqMessaging` | Exchange and queue routing |
| [Azure Service Bus](ServiceBus/README.md) | `AddAzureServiceBusMessaging` | Queue or topic delivery |
| [MSMQ](Msmq/README.md) | `AddMsmqMessaging` | Windows target only |
| [Azure Queue Storage](Queue/README.md) | `AddAzureQueueStorage` | Explicit receive, visibility and acknowledgement operations |

[MessageEnvelope](MessageEnvelope.cs) associates a payload with a message ID, correlation ID and enqueue time. [RetryPolicy](RetryPolicy.cs) supplies bounded retries. Choose one retry owner for an operation to avoid multiplying attempts across layers.
