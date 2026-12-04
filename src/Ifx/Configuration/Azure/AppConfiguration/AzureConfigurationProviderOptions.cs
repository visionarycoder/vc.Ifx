namespace vc.Ifx.Configuration.Azure.AppConfiguration;

/// <summary>
/// Configuration options for Azure App Configuration provider.
/// </summary>
public sealed class AzureConfigurationProviderOptions
    : ConfigurationProviderOptions
{
    /// <summary>
    /// The endpoint URI for the Azure App Configuration service.
    /// </summary>
    /// <example>https://your-config.azconfig.io</example>
    public Uri? Endpoint { get; set; }

    /// <summary>
    /// The label to use for environment-specific configuration (e.g., "Development", "Testing", "Staging", "Production").
    /// </summary>
    public string Label { get; set; } = "Production";

    /// <summary>
    /// The sentinel key used to trigger configuration refresh.
    /// </summary>
    public string SentinelKey { get; set; } = "App:Sentinel";

    /// <summary>
    /// Whether to use connection string authentication instead of managed identity.
    /// </summary>
    public bool UseConnectionString { get; set; } = false;

    /// <summary>
    /// The connection string for Azure App Configuration (when UseConnectionString is true).
    /// </summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// Whether to enable automatic refresh of configuration values.
    /// </summary>
    public bool EnableRefresh { get; set; } = true;
}
