using System.Collections.Concurrent;
using Azure;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using vc.Ifx.Providers.Secrets;
using vc.Ifx.Secrets.Azure.KeyVault;

namespace vc.Ifx.UnitTests.Secrets.AzureKeyVault;

internal sealed class KeyVaultTestContext : IDisposable
{
    internal ManualTimeProvider Clock { get; } = new();
    internal MemoryCache Cache { get; } = new(new MemoryCacheOptions());
    internal FakeSecretClient Client { get; } = new();
    internal KeyVaultOptions Options { get; } = new();

    internal KeyVaultSecretProvider Create(ILogger<KeyVaultSecretProvider>? logger = null) =>
        new(Client, Microsoft.Extensions.Options.Options.Create(Options), Cache,
            logger ?? NullLogger<KeyVaultSecretProvider>.Instance, Clock);

    internal static Response<KeyVaultSecret> Response(string? value = "secret") =>
        Azure.Response.FromValue(SecretModelFactory.KeyVaultSecret(
            SecretModelFactory.SecretProperties(name: "name"), value), Mock.Of<Azure.Response>());

    public void Dispose() => Cache.Dispose();
}
