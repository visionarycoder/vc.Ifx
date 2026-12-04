---
title: "vc.Ifx.Hosting.AspNetCore.Proxies"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Hosting.AspNetCore.Proxies

ASP.NET Core identity and outbound authentication adapters for vc.Ifx proxies.

## Contracts And Trust

Import `vc.Ifx.Hosting.AspNetCore.Proxies.Interceptors` for registration.
Register request-scoped adapters through the host. The host owns authentication
schemes, tenant directories and authorization policies.
The host must authenticate inbound requests and validate issuer, audience,
signature and lifetime before populating `HttpContext.User`.
ASP.NET Core retains model binding ownership. Do not bind user or tenant authority
from request DTOs; resolve the context providers instead. The [identifier binder](Identification/EntityIdModelBinder.cs) handles identifier conversion.

The default user provider accepts exactly one authenticated identity, ignores
unauthenticated identities, and rejects conflicting subject/tenant claims.
Roles and permissions are case-sensitive. Roles do not implicitly grant
permissions; supply host policy through the existing override hook. User lookup
and validation are restricted to the current authenticated subject, not a
fictional directory. Anonymous contexts retain the `anonymous` identifier but
are never validated as authenticated users.

Tenant authority comes only from authenticated `tenant_id`, `tid` or `tenantid`
claims. IDs are 1-128 ASCII letters, digits, hyphens or underscores. Headers,
subdomains and `/tenant/{id}` or `/t/{id}` paths are hints only: the protected
extraction hooks return a tenant only when it matches the authenticated claim.
The default extraction uses claims, not arbitrary route/host values. Cross-tenant
switches and public `HttpContext.Items` overrides are rejected. Replace the tenant
provider for host-authorized multi-tenant switching. The fallback `default`
context is inactive, and tenant ID lookup returns null without authority.
`IsTenantValid` checks syntax only, not membership or subscription status.

Request values are copied before asynchronous enrichment. No request context is
cached, disposed, or used after the enrichment await. Explicit cancellation and
`RequestAborted` propagate; failures are not silently turned into successful
anonymous operations. Client IP uses `Connection.RemoteIpAddress`: configure
trusted forwarded-header middleware in the host, never trust raw forwarded headers.
Optional metadata headers must have one bounded, control-free value.

Outbound bearer adapters reject missing or malformed credentials, replace stale
values for their configured credential header, propagate cancellation and downstream exceptions unchanged,
and never classify authentication failures as transient. Web JWT validation is
delegated to `ITokenProvider`; legacy WebJwtOptions issuer/signing fields do not
configure inbound validation. These authentication adapters do not perform retries.

## Registration And Migration

Registration supplies logging, HTTP context access and HTTP client infrastructure
where required. Ordered interceptors and security enrichers are registered once
per implementation type. Request-dependent providers and secret-backed bearer
interceptors are scoped. Key Vault still requires a host `ISecretProvider`.
Registration does not build a nested service provider.

The aggregate interceptor registration selects the core resilience interceptor
as its sole retry owner. `AddRetryInterceptor` remains available for explicitly
composed pipelines; do not combine it with another retrying policy. Bearer factory
registrations are idempotent and first-registration-wins. The legacy no-token
enricher delegate is checked for cancellation before and after it completes.
Typed JWT registration now requires a valid `JwtOptions` subclass instead of
silently ignoring the supplied type. Setup validation rejects singleton identity
providers; normal DI scope validation remains the host's responsibility.
Core resilience configuration remains owned by the injected Polly pipeline;
`ProxyOptions` does not reconfigure a separately supplied Polly pipeline. The scoped
`DefaultProxyPipeline` resolves `IEnumerable<IInterceptor>` and sorts it by `Order`. Canonical `IProxyAuthorizationPolicy`
registrations compose with the core's legacy policy bridge; the adapter does not
wrap legacy policies a second time. Authorization remains explicit: a pipeline
without policies is not an authorization boundary.

Hosts relying on unauthenticated tenant headers, arbitrary tenant lookup, implicit
Admin permissions, anonymous validation, swallowed cancellation, or missing-token
requests must migrate to explicit authentication/authorization policy. Existing
hosts should use the registration methods above. Invoke the HTTP context
providers only inside a request; background jobs must carry an explicit snapshot.

References: [ASP.NET Core HttpContext guidance](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/use-http-context),
[trusted forwarded headers](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer),
and [RFC 6750 bearer authorization](https://www.rfc-editor.org/rfc/rfc6750#section-2.1).

See the [interceptor inventory](../../../Proxy/Interceptors/README.md) for the seven default registrations and optional policies.
