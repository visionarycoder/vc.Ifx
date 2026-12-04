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

internal sealed class ManualTimeProvider : TimeProvider
{
    internal DateTimeOffset Now { get; set; } = new(2026, 9, 9, 0, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => Now;
}
