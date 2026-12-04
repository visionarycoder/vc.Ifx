---
title: "vc.Ifx.Secrets"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Secrets

Register [ISecretProvider](ISecretProvider.cs) with [AddSecrets](SecretServiceCollectionExtensions.cs). The first registered provider wins. Use `AddNullSecrets()` to opt into a provider that returns null.

```csharp
using vc.Ifx.Secrets;

services.AddSecrets(configuration);
```

[Key Vault](Azure/KeyVault/README.md) requires a vault URI for remote access. Set `KeyVault:UseLocalSecrets` to true for [local configuration](Local/LocalSecretProvider.cs). The default local prefix is `Secrets`. A missing URI never selects local mode implicitly.

When startup already owns an `ISecretProvider`, import `vc.Ifx.Configuration` and await `services.AddConnectionStringFromSecretAsync(provider, name, cancellationToken)` before building the container. A missing or blank value fails registration. Avoid constructing a second service provider during registration.
