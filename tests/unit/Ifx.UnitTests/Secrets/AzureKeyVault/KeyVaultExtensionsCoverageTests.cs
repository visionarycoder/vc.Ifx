using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using vc.Ifx.Secrets;
using vc.Ifx.Secrets.Azure.KeyVault;
using vc.Ifx.Secrets.Local;

namespace vc.Ifx.UnitTests.Secrets.AzureKeyVault;

[TestClass]
public sealed class KeyVaultExtensionsCoverageTests
{
    [TestMethod]
    public async Task LocalRegistrationUsesACopyOfTheConfiguredPrefix()
    {
        using var configuration = new ConfigurationManager();
        configuration["Local:Example"] = "fixture";
        var services = new ServiceCollection();
        KeyVaultOptions? configured = null;
        services.AddAzureKeyVaultSecrets(configuration, options =>
        {
            options.UseLocalSecrets = true;
            options.LocalSecretsPrefix = "Local";
            configured = options;
        });
        configured!.LocalSecretsPrefix = "Changed";
        using var provider = services.BuildServiceProvider();
        var secrets = provider.GetRequiredService<ISecretProvider>();
        secrets.Should().BeOfType<LocalSecretProvider>();
        (await secrets.GetAsync("Example")).Should().Be("fixture");
    }
}
