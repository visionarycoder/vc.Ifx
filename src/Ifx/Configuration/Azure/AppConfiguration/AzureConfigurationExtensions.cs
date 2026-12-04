using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace vc.Ifx.Configuration.Azure.AppConfiguration;

/// <summary>Registers configuration options or explicitly adds an Azure configuration source.</summary>
public static class AzureConfigurationExtensions
{
    public static string ConfigurationKey { get; set; } = "AzureAppConfiguration";

    public static IServiceCollection AddAzureAppConfiguration(this IServiceCollection services, IConfiguration configuration, Action<AzureConfigurationProviderOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        var options = new AzureConfigurationProviderOptions { CacheExpiration = TimeSpan.FromSeconds(30) };
        configuration.GetSection(ConfigurationKey).Bind(options);
        configure?.Invoke(options);
        services.TryAddSingleton(options);
        return services;
    }

    public static IConfigurationBuilder AddAzureAppConfiguration(this IConfigurationBuilder builder, AzureConfigurationProviderOptions options)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(options);
        if (options.Endpoint is null && !options.UseConnectionString)
            return builder;
        options.Validate();
        return builder.AddAzureAppConfiguration(sdk => options.ApplyTo(sdk));
    }
}
