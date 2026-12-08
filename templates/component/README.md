---
title: Lightweight component starting point
doc_type: guide
status: active
last_updated: 2026-12-07
---

# Lightweight component starting point

Use `Contract.cs.txt` and `Service.cs.txt` as examples for the component that
owns the capability. They require only Ifx and the standard task and
cancellation APIs.

1. Put the public interface and boundary payloads from `Contract.cs.txt` in
   the owning component's `.Contract` project. Rename the types for the
   component's vocabulary, put each top-level type in its own matching
   `.cs` file and apply the contract project's namespace. Governed suites
   verify and publish the contract through their adopted procedure before
   starting the service.
2. Put the implementation from `Service.cs.txt` in that component's
   `.Service` project, using its own namespace and the approved reference to
   the contract artifact. The example echoes the request. Implement application
   work using the component's approved internal handler and response design.
3. Register the approved typed proxy at the composition root before
   connecting components. Consumers reference the provider's public contract
   through the approved call path.

The request is a plain record. It needs no logger, disposable base class, database
connection, or interceptor attributes. The marked contract supports Task, Task<T>,
ValueTask and ValueTask<T>, with a request and CancellationToken.

Add caching, retries and authentication only where requirements call for them.
Microsoft cache APIs and token validation APIs remain valid implementation choices.
For HTTP retries, start with Microsoft.Extensions.Http.Resilience configuration;
restrict retries to operations whose repeat execution is safe. Configure token
validation with the application's issuer, audience and signing-key requirements.
The template intentionally supplies no authentication defaults or retry loop.

VC1500, VC1501 and VC1502 are disabled by default. Existing teams can explicitly
enable them in .editorconfig as optional interceptor preferences; they are not
general Microsoft API prohibitions or proof that a component boundary is secure.
Mandatory proxy boundary policies remain separate.
