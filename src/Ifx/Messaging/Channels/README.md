---
title: "vc.Ifx.Messaging.Channels"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Messaging.Channels

Channels provide in-process messaging with `System.Threading.Channels`. The bus is a singleton shared by `IMessageBus` and `IMessagePublisher`. Messages do not survive a process restart.

```csharp
using vc.Ifx.Messaging.Channels;

services.AddChannelMessaging();
services.AddChannelMessageHandler<OrderPlacedHandler, OrderPlaced>("accounting");
```

The handler must implement `IMessageHandler<OrderPlaced>` and the message must implement `IMessage`. Start the host to run the registered consumer. See the [registration code](ServiceCollectionExtensions.cs) and [other providers](../README.md).
