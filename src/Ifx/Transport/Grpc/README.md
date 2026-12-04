---
title: "vc.Ifx.Transport.Grpc.Dispatch"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Transport.Grpc.Dispatch

[GrpcRemoteDispatcher](Dispatch/GrpcRemoteDispatcher.cs) implements remote typed dispatch in `vc.Ifx.Transport.Grpc.Dispatch`. The [protobuf contract](Dispatch/GenericInvoker.proto) defines the unary `GenericInvoker.Invoke` method.

## Stable Contracts

Existing GrpcRemoteDispatcher(ISerializer), GenericGrpcClient(GrpcChannel),
and no-token DispatchAsync/InvokeAsync signatures remain. Required-token
overloads forward cancellation to the generated unary call. IRequest,
IRemoteDispatcher, ISerializer and EndpointResolution are unchanged.

The protobuf service remains GenericInvoker/Invoke. InvokeRequest keeps
requestType field 1 and payload field 2; InvokeResponse keeps payload field 1.
Generated global C# types and the request wire discriminator typeof(TRequest).Name
are retained. Hosts must keep simple request names unique; changing the
discriminator or generated namespaces requires a separate protocol migration.

The serializer defines the payload format; the adapter does not introduce a
second JSON mapper or change returned values. Request and endpoint are required.
Remote endpoints must have an absolute HTTP(S) URI and IsLocal=false. HTTP is
supported for explicitly selected development/h2c endpoints, not secure defaults.
Missing URI retains the existing InvalidOperationException behavior. Arguments,
serializer failures and RPC status failures propagate without ordinary-failure
conversion or an additional retry layer.

## Transport Ownership

The default dispatcher owns and disposes a per-call GrpcChannel, preserving the
existing lifecycle. The GrpcChannelOptions overload supports host-selected
transport, credentials and call configuration, including fake HttpMessageHandler
tests without network I/O. SDK options govern handler/client ownership; avoid
sharing a handler configured for disposal across per-call channels.

For production channel reuse, supply the generated-client factory overload.
Its clients/channels are borrowed and must be managed by the host. Factory null
results fail explicitly. GenericGrpcClient also accepts a borrowed generated
client for testing/reuse; it never disposes the supplied channel or client.
Every unary AsyncUnaryCall is disposed on success, failure and cancellation.

Caller cancellation is checked before transport and before deserialization.
A canceled RPC becomes OperationCanceledException only when the caller token is
canceled, preserving that token and the original RPC exception. Server-reported
Cancelled without caller cancellation and DeadlineExceeded remain RpcException.
Successful responses arriving after cancellation are not deserialized.
The default channel requests normal .NET cancellation exceptions. Supplied
channels/factories retain their SDK policy, and the wrapper normalizes caller
cancellation consistently. Configure deadlines/budgets in the host and avoid
stacking a Pipeline retry policy with gRPC service-config retries.

## Generated code

The build generates protobuf and gRPC bindings under `obj`. Change the protocol in the source `.proto` file and verify client and server compatibility. [GenericGrpcClient](Dispatch/GenericGrpcClient.cs) owns the client adapter.
