using System.Collections.Concurrent;
using Azure;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using vc.Ifx.Secrets.Azure.KeyVault;

namespace vc.Ifx.UnitTests.Secrets.AzureKeyVault;

internal sealed class FakeSecretClient : SecretClient
{
    internal ConcurrentQueue<(string Name, string? Version, CancellationToken Token)> Calls { get; } = new();

    internal Func<string, string?, CancellationToken, Task<Response<KeyVaultSecret>>> Retrieve { get; set; } =
        (name, version, token) => Task.FromResult(KeyVaultTestContext.Response());

    public override Task<Response<KeyVaultSecret>> GetSecretAsync(string name, string? version = null,
        CancellationToken cancellationToken = default)
    {
        Calls.Enqueue((name, version, cancellationToken));
        return Retrieve(name, version, cancellationToken);
    }
}
