using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using vc.Ifx.Secrets.Azure.KeyVault;
using vc.Ifx.Secrets.Local;

namespace vc.Ifx.Secrets;

/// <summary>Registers explicit local or remote secret retrieval.</summary>
public static class SecretServiceCollectionExtensions
{
    /// <summary>Registers a secret provider using validated configuration and an optional override.</summary>
    /// <param name="services">The application's service collection.</param>
    /// <param name="configuration">Configuration containing the KeyVault section.</param>
    /// <param name="configure">An optional options override applied after configuration binding.</param>
    /// <returns>The supplied service collection.</returns>
    /// <remarks>
    /// Local mode requires UseLocalSecrets=true; a missing vault URI is a configuration error.
    /// Remote mode preserves pre-registered SecretClient, TokenCredential, and TimeProvider
    /// instances. Otherwise it uses noninteractive DefaultAzureCredential and SDK-only retries.
    /// Options are snapshotted at registration; configuration reload still applies to local values.
    /// </remarks>
    public static IServiceCollection AddSecrets(this IServiceCollection services,
        IConfiguration configuration, Action<KeyVaultOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        var configured = new KeyVaultOptions();
        configuration.GetSection("KeyVault").Bind(configured);
        configure?.Invoke(configured);
        KeyVaultOptions settings = KeyVaultSettings.Snapshot(configured);

        if (settings.UseLocalSecrets)
        {
            services.TryAddSingleton<ISecretProvider>(new LocalSecretProvider(configuration, settings));
        }
        else
        {
            KeyVaultRegistration.Register(services, settings);
        }

        services.TryAddSingleton<IOptions<KeyVaultOptions>>(Options.Create(KeyVaultSettings.Snapshot(settings)));
        return services;
    }

    /// <summary>Registers the null provider when secret retrieval is intentionally disabled.</summary>
    /// <param name="services">The application's service collection.</param>
    /// <returns>The supplied service collection.</returns>
    public static IServiceCollection AddNullSecrets(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddSingleton<ISecretProvider>(NullSecretProvider.Instance);
        return services;
    }
}
