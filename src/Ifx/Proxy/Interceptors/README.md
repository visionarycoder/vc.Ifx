---
title: Interceptor order and ownership
doc_type: reference
status: active
last_updated: 2026-12-04
---

# Interceptor order and ownership

[PipelineInvoker](../../Pipeline/PipelineInvoker.cs) wraps typed requests. [DefaultProxyPipeline](../DefaultProxyPipeline.cs) wraps transport calls. Both snapshot [IInterceptor](../../IInterceptor.cs) registrations and apply a stable ascending sort. Lower orders are outermost. Completion unwinds in reverse order. A policy that implements only one invocation path forwards the other.

All 31 built-in implementations declare a public integer `Order`. The interface still defaults to zero for existing consumers. [InterceptorOrderTests](../../../../tests/unit/Ifx.UnitTests/Architecture/InterceptorOrderTests.cs) checks every concrete implementation, including the open generic adapter.

## What to register

Use `services.AddInterceptor<T>()` for individual policies. The first registration of a type selects its lifetime. Keep request-dependent collaborators in a request scope. Register only one retry owner for an operation.

[AddProxyInterceptors](../../Hosting/AspNetCore/Proxies/Interceptors/ProxyInterceptorExtensions.cs) registers seven policies. Their execution order is security, telemetry, correlation, resilience, caching, logging and auditing. Timing requires separate registration. A cache hit bypasses inner logging and auditing by default.
Register `AddCacheHitAuditing()` and set `ProxyContext.AuditCacheHits` for operations that require an audit record on a hit. These calls run authorization first and then audit around caching. Keep the authorization policy in the same proxy pipeline.

## Timing, metrics and tracing

| Policy | Scope and output | When to use it |
| --- | --- | --- |
| [MetricsInterceptor](MetricsInterceptor.cs) | Typed request counters for total, failed and cancelled requests, plus the `request_duration_ms` histogram through `IMetrics` | Measure logical requests, including time spent inside the typed retry policy. |
| [TimingInterceptor](Logging/TimingInterceptor.cs) | Proxy start and end times, elapsed metadata and threshold-based log messages. Default thresholds are 1,000 and 5,000 ms. | Diagnose individual slow calls when metadata or threshold alerts are required. |
| [LoggingInterceptor](Logging/LoggingInterceptor.cs) | Proxy start, outcome and exception logs with elapsed time | Record outcomes of calls that reach the logging stage. |
| [TelemetryInterceptor](Telemetry/TelemetryInterceptor.cs) | Proxy activity tags for duration, success and errors | Trace transport operations across process boundaries. |

Metrics and timing measure different stages and publish different outputs. A typed request can make several proxy calls. Do not add those durations together. Timing and proxy resilience both use order 10, so registration order determines whether timing observes one logical call or each attempt. Proxy logging already includes duration. Enable timing separately when its metadata or thresholds add information.

## Recommended moves for a future major version

Keep public namespaces stable in 4.0.1. When moving a type, change its namespace and all references with the file.

- Move the six typed policies in the root of this folder to `Pipeline/Interceptors`. Put metrics and tracing together in `Pipeline/Interceptors/Observability`. Keep authorization, caching, logging and resilience with their respective typed policies.
- Move proxy timing and telemetry to `Proxy/Interceptors/Observability`. Keep outcome logging under `Logging`. Share time measurement only between policies at the same execution boundary. Retain separate metrics and logging outputs.
- Group circuit breaking and retries with rate limiting under `Proxy/Interceptors/Resilience`. Keep authentication, authorization, auditing, caching, correlation and query filtering in their current capability folders. Keep ASP.NET Core adapters under Hosting.
- `OrderedInterceptor<TInner>` overrides a supplied policy's priority without modifying its implementation. It also forwards both invocation shapes and the resilience marker. Only tests instantiate it in this repository. Reserve it for externally owned policies or per-registration overrides. If consumers need neither, retire it in a major release and require `Order` on the interface.

## Implementation inventory

Paths link to the current source. Null implementations are separate registrations and can have different priorities from their active counterparts.

### Typed requests

| Implementation | Default order | Purpose |
| --- | ---: | --- |
| [AuthInterceptor](AuthInterceptor.cs) | -200 | Authorize typed requests before caching |
| [CachingInterceptor](CachingInterceptor.cs) | 0 (configurable) | Cache query responses by caller-supplied key |
| [TracingInterceptor](TracingInterceptor.cs) | 0 | Create and close a typed request span |
| [MetricsInterceptor](MetricsInterceptor.cs) | 50 | Count requests and record a duration histogram |
| [LoggingInterceptor](LoggingInterceptor.cs) | 100 | Log typed dispatch outcomes |
| [ResilienceInterceptor](ResilienceInterceptor.cs) | 200 | Apply a caller-selected typed resilience policy |

### Proxy operations

| Implementation | Default order | Purpose |
| --- | ---: | --- |
| [Security/NullSecurityInterceptor](Security/NullSecurityInterceptor.cs) | -200 | Pass through without applying the policy |
| [Security/SecurityInterceptor](Security/SecurityInterceptor.cs) | -200 | Apply security enrichers and authorization policies |
| [Telemetry/NullTelemetryInterceptor](Telemetry/NullTelemetryInterceptor.cs) | -50 | Pass through without applying the policy |
| [Telemetry/TelemetryInterceptor](Telemetry/TelemetryInterceptor.cs) | -50 | Trace proxy operations using ActivitySource |
| [Authentication/JwtAuthenticationInterceptor](Authentication/JwtAuthenticationInterceptor.cs) | 0 | Supply an outbound authentication token |
| [Authentication/KeyVaultJwtInterceptor](Authentication/KeyVaultJwtInterceptor.cs) | 0 | Obtain an outbound token from ISecretProvider |
| [Correlation/CorrelationInterceptor](Correlation/CorrelationInterceptor.cs) | 0 | Propagate the operation correlation ID |
| [Correlation/NullCorrelationInterceptor](Correlation/NullCorrelationInterceptor.cs) | 0 | Pass through without applying the policy |
| [QueryFiltering/QueryFilterInterceptor](QueryFiltering/QueryFilterInterceptor.cs) | 0 | Validate and apply serialized query filters |
| [Resilience/RateLimitingInterceptor](Resilience/RateLimitingInterceptor.cs) | 0 | Limit admitted operations |
| [Retries/CircuitBreakerInterceptor](Retries/CircuitBreakerInterceptor.cs) | 0 | Stop calls while the circuit is open |
| [Logging/TimingInterceptor](Logging/TimingInterceptor.cs) | 10 | Record elapsed metadata and threshold logs |
| [Resilience/ResilienceInterceptor](Resilience/ResilienceInterceptor.cs) | 10 | Compose proxy retry, circuit breaking and timeout |
| [Caching/CachingInterceptor](Caching/CachingInterceptor.cs) | 50 | Apply proxy cache keys and response policies |
| [Logging/LoggingInterceptor](Logging/LoggingInterceptor.cs) | 100 | Log proxy outcomes and elapsed time |
| [Logging/NullLoggingInterceptor](Logging/NullLoggingInterceptor.cs) | 100 | Pass through without applying the policy |
| [Caching/NullCachingInterceptor](Caching/NullCachingInterceptor.cs) | 150 | Pass through without applying the policy |
| [Resilience/NullResilienceInterceptor](Resilience/NullResilienceInterceptor.cs) | 180 | Pass through without applying the policy |
| [Retries/NullRetryInterceptor](Retries/NullRetryInterceptor.cs) | 200 | Pass through without applying the policy |
| [Retries/RetryInterceptor](Retries/RetryInterceptor.cs) | 200 | Retry classified transport exceptions |
| [Auditing/AuditingInterceptor](Auditing/AuditingInterceptor.cs) | 300 | Send audit records to configured sinks |
| [Auditing/NullAuditingInterceptor](Auditing/NullAuditingInterceptor.cs) | 300 (configurable) | Pass through without applying the policy |

### ASP.NET Core adapters

| Implementation | Default order | Purpose |
| --- | ---: | --- |
| [JwtBearerInterceptor](../../Hosting/AspNetCore/Proxies/Interceptors/Security/Web/JwtBearerInterceptor.cs) | 0 | Apply a configured bearer token |
| [WebJwtInterceptor](../../Hosting/AspNetCore/Proxies/Interceptors/Security/Web/WebJwtInterceptor.cs) | 0 | Obtain the token through the web token provider |

### Shared adapter

| Implementation | Default order | Purpose |
| --- | ---: | --- |
| [OrderedInterceptor](OrderedInterceptor.cs) | Supplied by caller | Override order and forward the inner policy |
