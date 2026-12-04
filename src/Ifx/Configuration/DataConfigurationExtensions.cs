using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using vc.Ifx.Secrets;

namespace vc.Ifx.Configuration;

/// <summary>
/// Extension methods for configuring database connections and connection strings.
/// </summary>
public static class DataConfigurationExtensions
{
    /// <summary>
    /// Adds a connection string from configuration to the service collection.
    /// </summary>
    /// <param name="services">The service collection to add the connection string to.</param>
    /// <param name="configuration">The configuration containing the connection string.</param>
    /// <param name="connectionName">The name of the connection string in configuration.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddConnectionString(this IServiceCollection services, IConfiguration configuration, string connectionName)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionName);
        string? connectionStringValue = configuration.GetConnectionString(connectionName);

        if (string.IsNullOrWhiteSpace(connectionStringValue))
        {
            throw new InvalidOperationException($"Connection string '{connectionName}' is not configured.");
        }
        services.AddSingleton(connectionStringValue);
        return services;
    }

    /// <summary>
    /// Adds a named connection string from configuration to the service collection.
    /// </summary>
    /// <param name="services">The service collection to add the connection string to.</param>
    /// <param name="configuration">The configuration containing the connection string.</param>
    /// <param name="connectionName">The name of the connection string in configuration.</param>
    /// <param name="serviceName">The service name to register the connection string under.</param>
    public static IServiceCollection AddNamedConnectionString(
        this IServiceCollection services,
        IConfiguration configuration,
        string connectionName,
        string serviceName)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionName);
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceName);
        string? connectionStringValue = configuration.GetConnectionString(connectionName);
        if (string.IsNullOrWhiteSpace(connectionStringValue))
        {
            throw new InvalidOperationException($"Connection string '{connectionName}' is not configured.");
        }
        services.AddKeyedSingleton(serviceName, connectionStringValue);
        return services;
    }

    /// <summary>Resolve the connection string during asynchronous startup, before building the container.</summary>
    public static async Task<IServiceCollection> AddConnectionStringFromSecretAsync(this IServiceCollection services,
        ISecretProvider secretProvider, string secretName, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(secretProvider);
        ArgumentException.ThrowIfNullOrWhiteSpace(secretName);
        cancellationToken.ThrowIfCancellationRequested();
        string? value = await secretProvider.GetAsync(secretName, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Connection string secret '{secretName}' is not available or empty.");

        return services.AddSingleton(value);
    }
}
