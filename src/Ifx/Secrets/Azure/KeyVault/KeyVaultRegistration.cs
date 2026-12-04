using Azure.Core;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace vc.Ifx.Secrets.Azure.KeyVault;

internal static class KeyVaultRegistration
{
    internal static void Register(IServiceCollection services, KeyVaultOptions settings)
    {
        KeyVaultSettings.ValidateRemote(settings, requireUri: true);
        services.AddMemoryCache();
        services.TryAddSingleton<TimeProvider>(TimeProvider.System);
        services.TryAddSingleton<TokenCredential>(_ =>
            new DefaultAzureCredential(new DefaultAzureCredentialOptions { ExcludeInteractiveBrowserCredential = true }));
        services.TryAddSingleton(KeyVaultSettings.CreateClientOptions(settings));
        services.TryAddSingleton(provider => new SecretClient(settings.VaultUri!,
            provider.GetRequiredService<TokenCredential>(), provider.GetRequiredService<SecretClientOptions>()));
        services.TryAddSingleton<ISecretProvider>(provider => new KeyVaultSecretProvider(
            provider.GetRequiredService<SecretClient>(), Options.Create(KeyVaultSettings.Snapshot(settings)),
            provider.GetRequiredService<IMemoryCache>(),
            provider.GetService<ILogger<KeyVaultSecretProvider>>() ?? NullLogger<KeyVaultSecretProvider>.Instance,
            provider.GetRequiredService<TimeProvider>()));
    }
}
