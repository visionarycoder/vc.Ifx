---
title: "vc.Ifx.Proxy"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Proxy

The Ifx runtime composes transport-independent invocation policies around one replaceable transport.
Register policies with `AddInterceptor<T>()` and the scoped pipeline with `AddProxyPipeline()`.
The shared vc.Ifx.IInterceptor contract requires Order. Lower values run first and ties preserve registration order.
Ties preserve registration order. A policy can replace the per-call ProxyContext passed to the next delegate.
The transport receives that context. Keep scoped dependencies within a request scope.

## Policy Boundaries

- Retry is opt-in. `RetryInterceptor` only handles `RetryableTransportException`,
  using a validated options snapshot, bounded attempts, exponential backoff with
  jitter, and a 30-second delay cap. Zero retries means one attempt. A transport
  must classify a failure as retryable only when replaying that operation is safe.
  Do not stack it with another retry layer without an explicit attempt budget.
- The standalone `CircuitBreakerInterceptor` uses Polly 8's compatibility API
  to preserve consecutive exception counts, including a threshold of one. It
  excludes cancellation, does not retry, and rejects nonpositive thresholds or
  break durations. New combined resilience policies use `ResiliencePipeline`;
  its default retry/breaker classifiers handle explicitly retryable transport
  exceptions. Do not register both breaker policies for the same boundary.
- Default cache policy requires GET or HEAD, or an explicit operation policy;
  a missing method does not establish that an operation is safe to cache.
  Explicit keys/policies must include all identity, tenant, request, and result
  distinctions relevant to the result. A response cache is not authorization.
  Default keys use structured JSON before hashing, including payload, service,
  identity metadata, and normalized relevant headers. Nonserializable requests
  require a custom key provider. Cache keys are internal, versionable artifacts.
- `AddCaching` retains null providers until explicit providers are chosen.
  Options and logging are registered with the cache services. Authentication and
  authorization policies must be configured explicitly by the host.
- `IProxyAuthorizationPolicy` is the canonical enforcement port consumed by
  `SecurityInterceptor`. Every legacy `AuthorizationExtensions` registration
  installs one scoped bridge over `IAuthorizationPolicy`; all registered legacy
  policies must authorize. Empty, null, or failed legacy results deny. Explicit
  policies replace only the legacy null fallback; canonical host policies remain
  independent and also must authorize. Cancellation propagates through the bridge
  and security interceptor. Register security in the actual pipeline; registering
  policy objects alone does not insert an interceptor into arbitrary pipelines.
- Correlation is copied to both `ProxyContext.CorrelationId` and the legacy Items
  key. Audit records retain null duration until a measurement exists; unknown is
  different from zero elapsed time.
- `MemoryProxyCache.ClearAsync` atomically invalidates the instance's generation;
  old entries expire normally, and unrelated shared-cache entries are untouched.
  Response envelopes are copied on storage and retrieval; payload objects are not
  deep-cloned and must be treated as immutable by the caller.
- Built-in caching consumes duration, operation policies, response predicates,
  and custom key generation. `DefaultPriority` is policy metadata; the legacy
  `IProxyCache.SetAsync` port carries only an absolute expiration, not priority.
  `EnableEvictionLogging`, `MaxCacheSize`, `SlidingExpiration`, `MemorySizeLimit`,
  and `CachePolicy.ShouldRefresh` are retained passive compatibility settings,
  not implemented guarantees of this provider. Configure a host cache or custom
  `IProxyCache` for those requirements. Memory size is not measured in bytes.
  `AddDistributedCaching` is a legacy registration alias, not a distributed
  backend: it preserves null providers until explicitly replaced, and executes
  the configuration callback once. Supply a real distributed `IProxyCache` in
  the host; this package never silently supplies distributed consistency.
- Rate limiting uses the .NET segmented sliding-window implementation with ten
  segments, no queue, and atomic permit acquisition. The window must be at least
  10 milliseconds. Limits are per instance, operation, and user/client identity,
  not distributed limits. Dispose manually constructed interceptors; DI disposes
  container-owned instances. This replaces the racy prototype's exact timestamp
  queue with explicit segmented-window semantics.
- `DefaultTokenProvider` reads standard OAuth snake-case response fields, keeps
  caller-owned HttpClient settings unchanged, and never logs response bodies.
  Both validation entry points require a signed JWT; `SigningKey` is a UTF-8
  symmetric HMAC key. Missing keys fail closed. This provider does not implement
  JWKS discovery or asymmetric signing-key loading; use a host-specific
  `ITokenProvider` for those trust models. `ExtractClaims` is informational only.
- Outbound OAuth and secret-token interceptors now fail closed by default for
  missing credentials, errors, and timeouts. Their named failure switches permit
  deliberate unauthenticated fallback only when explicitly false. Invalid or
  expired tokens are never attached after rejection. Secret-token inspection
  checks encoding/lifetime only and trusts the configured secret source; it is
  not inbound authentication or signature validation. Default secret-token
  refresh returns unavailable; a subclass must implement a real issuer flow.
- Local configuration uses .NET configuration reload notifications, not a second
  file watcher. Explicit refresh reloads source files before invalidating cached
  objects, and disposal releases the owned root. Invalid section binding now
  propagates rather than silently returning a new default object; missing
  sections still return a default object. Async refresh can cancel while waiting
  for another refresh; the underlying JSON root reload is synchronous.
- Azure configuration explicit refresh now reloads the configuration root before
  clearing cached values, rather than merely dropping the cache. Its additive
  root constructor borrows an existing root unless ownership is transferred;
  notifications invalidate cached values and are disposed with the provider.
  The factory constructor builds an owned root for host startup customization
  or offline testing. Legacy builder registration validates Azure-specific
  settings immediately, including connection-string mode without an endpoint.
  `IsAvailable` checks local snapshot readability, not Azure connectivity.
  SDK sentinel refresh is demand-driven, not an automatically scheduled poll.
  `ApplyTo` configures SDK selectors/credentials without network loading. Invalid
  section bindings propagate; malformed scalar conversion retains its explicit
  fallback. Stop active reads/refreshes before disposing either provider.
- Ambient correlation data is copied per invocation and restored in a finally
  block, along with the previous correlation ID. Context dictionaries remain
  caller-owned mutable state; manually shared concurrent writes require locking.
  Header assignment replaces case-insensitive logical duplicates without changing
  the public dictionary comparer. Cache-Control directives are matched by name,
  not by substrings inside unrelated directive names.

## Policy selection

See the [interceptor inventory](Interceptors/README.md) for typed and transport paths, default orders and recommended ownership. [ASP.NET Core registration](../Hosting/AspNetCore/Proxies/README.md) composes the default proxy policies. [HTTP transport](Http/README.md) supplies the outbound adapter.
