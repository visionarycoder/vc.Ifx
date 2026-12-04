# Secret providers

Use `vc.Ifx.Secrets` for `ISecretProvider`, `NullSecretProvider`, `SecretOptions` and `KeyVaultOptions`. Local configuration lives in `vc.Ifx.Secrets.Local`. [Azure Key Vault](Azure/KeyVault/README.md) owns SDK registration and remote retrieval. Consumers depend on `ISecretProvider`.
