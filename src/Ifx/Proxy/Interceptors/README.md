---
title: Interceptor order and ownership
doc_type: reference
status: active
last_updated: 2026-12-05
---

# Interceptor order and ownership

[PipelineInvoker](../../Pipeline/PipelineInvoker.cs) wraps typed requests. [DefaultProxyPipeline](../DefaultProxyPipeline.cs) wraps transport calls. Both snapshot [IInterceptor](../../IInterceptor.cs) registrations and apply a stable ascending sort. Lower orders are outermost. Completion unwinds in reverse order. A policy that implements only one invocation path forwards the other.

Each implementation declares a public integer `Order`. [InterceptorOrderTests](../../../../tests/unit/Ifx.UnitTests/Architecture/InterceptorOrderTests.cs) checks every concrete implementation.

## What to register

Use `services.AddInterceptor<T>()` for individual policies. The first registration of a type selects its lifetime. Keep request-dependent collaborators in a request scope. Register only one retry owner for an operation.

[AddProxyInterceptors](../../Hosting/AspNetCore/Proxies/Interceptors/ProxyInterceptorExtensions.cs) registers seven policies. Their execution order is security, telemetry, correlation, resilience, caching, logging and auditing. Timing requires separate registration. A cache hit bypasses inner logging and auditing by default.
Register `AddCacheHitAuditing()` and set `ProxyContext.AuditCacheHits` for operations that require an audit record on a hit. These calls run authorization first and then audit around caching. Keep the authorization policy in the same proxy pipeline.

## Timing, metrics and tracing

| Policy | Scope and output | When to use it |
| --- | --- | --- |
| [MetricsInterceptor](../../Pipeline/Interceptors/Observability/MetricsInterceptor.cs) | Typed request counters for total, failed and cancelled requests, plus the `request_duration_ms` histogram through `IMetrics` | Measure logical requests, including time spent inside the typed retry policy. |
| [TimingInterceptor](Observability/TimingInterceptor.cs) | Proxy start and end times, elapsed metadata and threshold-based log messages. Default thresholds are 1,000 and 5,000 ms. | Diagnose individual slow calls when metadata or threshold alerts are required. |
| [LoggingInterceptor](Logging/LoggingInterceptor.cs) | Proxy start, outcome and exception logs with elapsed time | Record outcomes of calls that reach the logging stage. |
| [TelemetryInterceptor](Observability/TelemetryInterceptor.cs) | Proxy activity tags for duration, success and errors | Trace transport operations across process boundaries. |

Metrics and timing measure different stages and publish different outputs. A typed request can make several proxy calls. Do not add those durations together. Timing wraps the built-in proxy chain and records one duration for the entire call, including retries and retry delays. Proxy logging already includes duration. Enable timing separately when its metadata or thresholds add information.

Built-in typed and proxy span instrumentation records failed operations with an error status and the `error.type` attribute. Thrown exceptions use their type name and unsuccessful proxy responses use `response_failed`. Use this attribute in queries and alerts that previously read `error.message` or `proxy.error`. Keep exception details in explicitly configured application diagnostics.

## Migrating from 4.x

Declare `Order` on every custom `IInterceptor` implementation. Set the priority
on the implementation when replacing an `OrderedInterceptor<TInner>` wrapper.

Typed policies live in `vc.Ifx.Pipeline.Interceptors` capability namespaces.
Proxy timing and telemetry live in `vc.Ifx.Proxy.Interceptors.Observability`.
Proxy retry and circuit breaker types live in `vc.Ifx.Proxy.Interceptors.Resilience`.
Update imports and rebuild consumers.

## Implementation inventory

Paths link to the current source. Null implementations are separate registrations and can have different priorities from their active counterparts.

### Typed requests

| Implementation | Default order | Purpose |
| --- | ---: | --- |
| [AuthInterceptor](../../Pipeline/Interceptors/Authorization/AuthInterceptor.cs) | -200 | Authorize typed requests before caching |
| [CachingInterceptor](../../Pipeline/Interceptors/Caching/CachingInterceptor.cs) | 0 (configurable) | Cache query responses by caller-supplied key |
| [TracingInterceptor](../../Pipeline/Interceptors/Observability/TracingInterceptor.cs) | 0 | Create and close a typed request span |
| [MetricsInterceptor](../../Pipeline/Interceptors/Observability/MetricsInterceptor.cs) | 50 | Count requests and record a duration histogram |
| [LoggingInterceptor](../../Pipeline/Interceptors/Logging/LoggingInterceptor.cs) | 100 | Log typed dispatch outcomes |
| [ResilienceInterceptor](../../Pipeline/Interceptors/Resilience/ResilienceInterceptor.cs) | 200 | Apply a caller-selected typed resilience policy |

### Proxy operations

| Implementation | Default order | Purpose |
| --- | ---: | --- |
| [Observability/TimingInterceptor](Observability/TimingInterceptor.cs) | -210 | Time the complete proxy call |
| [Security/NullSecurityInterceptor](Security/NullSecurityInterceptor.cs) | -200 | Pass through without applying the policy |
| [Security/SecurityInterceptor](Security/SecurityInterceptor.cs) | -200 | Apply security enrichers and authorization policies |
| [Observability/NullTelemetryInterceptor](Observability/NullTelemetryInterceptor.cs) | -50 | Pass through without applying the policy |
| [Observability/TelemetryInterceptor](Observability/TelemetryInterceptor.cs) | -50 | Trace proxy operations using ActivitySource |
| [Authentication/JwtAuthenticationInterceptor](Authentication/JwtAuthenticationInterceptor.cs) | 0 | Supply an outbound authentication token |
| [Authentication/KeyVaultJwtInterceptor](Authentication/KeyVaultJwtInterceptor.cs) | 0 | Obtain an outbound token from ISecretProvider |
| [Correlation/CorrelationInterceptor](Correlation/CorrelationInterceptor.cs) | 0 | Propagate the operation correlation ID |
| [Correlation/NullCorrelationInterceptor](Correlation/NullCorrelationInterceptor.cs) | 0 | Pass through without applying the policy |
| [QueryFiltering/QueryFilterInterceptor](QueryFiltering/QueryFilterInterceptor.cs) | 0 | Validate and apply serialized query filters |
| [Resilience/RateLimitingInterceptor](Resilience/RateLimitingInterceptor.cs) | 0 | Limit admitted operations |
| [Resilience/CircuitBreakerInterceptor](Resilience/CircuitBreakerInterceptor.cs) | 0 | Stop calls while the circuit is open |
| [Resilience/ResilienceInterceptor](Resilience/ResilienceInterceptor.cs) | 10 | Compose proxy retry, circuit breaking and timeout |
| [Caching/CachingInterceptor](Caching/CachingInterceptor.cs) | 50 | Apply proxy cache keys and response policies |
| [Logging/LoggingInterceptor](Logging/LoggingInterceptor.cs) | 100 | Log proxy outcomes and elapsed time |
| [Logging/NullLoggingInterceptor](Logging/NullLoggingInterceptor.cs) | 100 | Pass through without applying the policy |
| [Caching/NullCachingInterceptor](Caching/NullCachingInterceptor.cs) | 150 | Pass through without applying the policy |
| [Resilience/NullResilienceInterceptor](Resilience/NullResilienceInterceptor.cs) | 180 | Pass through without applying the policy |
| [Resilience/NullRetryInterceptor](Resilience/NullRetryInterceptor.cs) | 200 | Pass through without applying the policy |
| [Resilience/RetryInterceptor](Resilience/RetryInterceptor.cs) | 200 | Retry classified transport exceptions |
| [Auditing/AuditingInterceptor](Auditing/AuditingInterceptor.cs) | 300 | Send audit records to configured sinks |
| [Auditing/NullAuditingInterceptor](Auditing/NullAuditingInterceptor.cs) | 300 (configurable) | Pass through without applying the policy |

### ASP.NET Core adapters

| Implementation | Default order | Purpose |
| --- | ---: | --- |
| [JwtBearerInterceptor](../../Hosting/AspNetCore/Proxies/Interceptors/Security/Web/JwtBearerInterceptor.cs) | 0 | Apply a configured bearer token |
| [WebJwtInterceptor](../../Hosting/AspNetCore/Proxies/Interceptors/Security/Web/WebJwtInterceptor.cs) | 0 | Obtain the token through the web token provider |
