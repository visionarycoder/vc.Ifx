---
title: "vc.Ifx.Pipeline"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Pipeline

The typed request dispatcher and transport pipeline use [IInterceptor](../IInterceptor.cs). Override the typed continuation for request policies and the proxy continuation for transport policies. The default implementation forwards the other path. Pass the supplied cancellation token to the next delegate. The compatibility overload can check cancellation before forwarding, but cannot interrupt work already running without a token.

## Invocation and Policy Order

PipelineInvoker snapshots registrations and runs lower Order values outermost, preserving registration order for ties, with reverse completion order. It rejects null collaborators/elements
and multiple interceptors with HandlesRequestResilience enabled. Exceptions propagate
without wrapping. Routing occurs at the terminal, so rejected or cached requests
do not dispatch. [Built-in priorities](../Proxy/Interceptors/README.md) determine the actual order. Authorization must precede caching to prevent
cached responses bypassing authorization.

Each invocation uses the existing Correlation.CurrentId or creates one, sharing
it through the call and restoring the previous value afterward, including failures.
Nested/concurrent invocations preserve AsyncLocal isolation.

LocalDispatcher resolves the exact IRequestHandler<TRequest,TResponse> from the
supplied IServiceProvider and forwards cancellation; missing handlers fail
clearly. The provider owns handler lifetimes. RegistryBasedResolver defaults
unregistered requests to local and reads the registry for each resolution, so
updated registrations are visible. InMemoryServiceRegistry supports concurrent
lookup/replacement. ServiceEntry requires a nonblank name and absolute HTTP(S)
URI. KubernetesDnsRegistry removes only a trailing Request suffix, lowercases the
name, and validates it as a DNS label; generic/invalid names fail explicitly.

HttpRemoteDispatcher validates remote HTTP(S) endpoints, sends JSON POST with the
caller token, validates status, reads/deserializes content, and disposes request
and response messages. It borrows HttpClient and ISerializer. Trace context is
injected through the platform DistributedContextPropagator, replacing nonstandard
baggage-* headers. JSON deserialization rejects null documents for response
contracts; serializer errors and unsuccessful status responses propagate.

## Interceptors

Caching retains the existing Query suffix convention for compatibility. Commands
bypass cache/key selection. Cache keys are application-owned and must include
all identity/tenant/authorization and result-type dimensions; keys are validated
as nonblank. TTL must be positive. A hit may contain null. Misses cache successful
results, including null, but never failed or canceled work. Cache failures
propagate. There is no single-flight or automatic cache invalidation.

Authorization exceptions stop the chain. Logging scopes are disposed and preserve
the same correlation used by the invoker; canceled operations are distinguished
from errors. Tracing records success/error/canceled, ends each created span once,
and disposes it once. Trace error tags include exception messages and are for a
trusted diagnostic sink, not clients.

Metrics increments requests_total for every completed invocation, plus
requests_failed_total or requests_canceled_total as appropriate, and records one
request_duration_ms sample. Logging and metrics accept an optional TimeProvider
for deterministic elapsed time. Diagnostic sink failures propagate; sinks should
be nonthrowing to avoid masking operation failures.

## Resilience and Migration

Use the new ResilienceInterceptor(ResiliencePipeline) constructor for Polly 8.
The existing AsyncPolicy constructor and DefaultPolicy() remain compatibility
entry points. Exactly one supplied policy runs; there is no nested default policy.
DefaultPolicy now returns a no-op policy because a generic request does not prove
replay safety. DefaultPipeline() likewise does not retry. Calling
DefaultPipeline(operationsAreReplaySafe: true) explicitly enables three retries,
200ms exponential jittered delay, only for HttpRequestException with no status or
408/429/502/503/504. Other statuses, arbitrary exceptions, and cancellation are
not transient by default. Optional TimeProvider allows deterministic delay tests.
Custom pipelines own their retry/timeout/circuit-breaker budgets. Avoid a second
retry policy in an HTTP/gRPC handler or another interceptor, and never opt in
without idempotency and replayable requests. Retry-After-aware protocols require
an application policy. The centrally pinned Polly packages are 8.6.4. The legacy AsyncPolicy API remains
available for compatibility; retaining that API does not imply a Polly 7 package dependency.

Behavior changes: live registry resolution replaces indefinitely stale cached
routes; invalid arguments/routes fail early; cancellation flows through built-ins;
metrics now counts failed/canceled calls in total; unsafe default retries are
disabled; HTTP baggage uses platform propagation. Existing positional
EndpointResolution and ServiceEntry constructor shapes are retained.

The gRPC adapter implements the cancellation-aware IRemoteDispatcher overload
and forwards its token to the gRPC call. Observability adapters retain their
interfaces and verify idempotent span End/Dispose behavior and the updated
metric meanings. Hosts register the resolver, dispatchers and policies explicitly.
