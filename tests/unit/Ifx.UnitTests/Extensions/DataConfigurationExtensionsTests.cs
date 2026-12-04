using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using vc.Ifx.Configuration;
using vc.Ifx.Secrets;

namespace vc.Ifx.UnitTests.Extensions;

/// <summary>
/// Unit tests for <see cref="DataConfigurationExtensions" />.
/// </summary>
[TestClass]
public sealed class DataConfigurationExtensionsTests
{
    #region AddConnectionString Tests

    [TestMethod]
    public void AddConnectionString_WithConfiguredConnectionString_RegistersSingletonString()
    {
        // Arrange
        const string connectionName = "primary";
        const string connectionString = "Server=test;Database=app;";
        IServiceCollection services = new ServiceCollection();
        IConfiguration configuration = CreateConfiguration(connectionName, connectionString);

        // Act
        IServiceCollection result = services.AddConnectionString(configuration, connectionName);

        // Assert
        result.Should().BeSameAs(services);
        using ServiceProvider serviceProvider = services.BuildServiceProvider();
        serviceProvider.GetRequiredService<string>().Should().Be(connectionString);
    }

    [TestMethod]
    public void AddConnectionString_WithNullServices_ThrowsArgumentNullException()
    {
        // Arrange
        IConfiguration configuration = CreateConfiguration("primary", "Server=test;");

        // Act
        Action action = () => DataConfigurationExtensions.AddConnectionString(null!, configuration, "primary");

        // Assert
        action.Should().ThrowExactly<ArgumentNullException>()
            .Which.ParamName.Should().Be("services");
    }

    [TestMethod]
    public void AddConnectionString_WithNullConfiguration_ThrowsArgumentNullException()
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();

        // Act
        Action action = () => services.AddConnectionString(null!, "primary");

        // Assert
        action.Should().ThrowExactly<ArgumentNullException>()
            .Which.ParamName.Should().Be("configuration");
    }

    [TestMethod]
    public void AddConnectionString_WithNullConnectionName_ThrowsArgumentNullException()
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();
        IConfiguration configuration = CreateConfiguration("primary", "Server=test;");

        // Act
        Action action = () => services.AddConnectionString(configuration, null!);

        // Assert
        action.Should().ThrowExactly<ArgumentNullException>()
            .Which.ParamName.Should().Be("connectionName");
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void AddConnectionString_WithWhitespaceConnectionName_ThrowsArgumentException(string connectionName)
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();
        IConfiguration configuration = CreateConfiguration("primary", "Server=test;");

        // Act
        Action action = () => services.AddConnectionString(configuration, connectionName);

        // Assert
        action.Should().ThrowExactly<ArgumentException>()
            .Which.ParamName.Should().Be("connectionName");
    }

    [TestMethod]
    public void AddConnectionString_WithMissingConnectionString_ThrowsInvalidOperationException()
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection().Build();

        // Act
        Action action = () => services.AddConnectionString(configuration, "missing");

        // Assert
        action.Should().ThrowExactly<InvalidOperationException>()
            .WithMessage("Connection string 'missing' is not configured.");
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void AddConnectionString_WithWhitespaceConnectionString_ThrowsInvalidOperationException(string? connectionString)
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();
        IConfiguration configuration = CreateConfiguration("primary", connectionString);

        // Act
        Action action = () => services.AddConnectionString(configuration, "primary");

        // Assert
        action.Should().ThrowExactly<InvalidOperationException>()
            .WithMessage("Connection string 'primary' is not configured.");
    }

    #endregion

    #region AddNamedConnectionString Tests

    [TestMethod]
    public void AddNamedConnectionString_WithConfiguredConnectionString_RegistersKeyedSingletonString()
    {
        // Arrange
        const string connectionName = "primary";
        const string serviceName = "database";
        const string connectionString = "Server=test;Database=app;";
        IServiceCollection services = new ServiceCollection();
        IConfiguration configuration = CreateConfiguration(connectionName, connectionString);

        // Act
        IServiceCollection result = services.AddNamedConnectionString(configuration, connectionName, serviceName);

        // Assert
        result.Should().BeSameAs(services);
        using ServiceProvider serviceProvider = services.BuildServiceProvider();
        serviceProvider.GetRequiredKeyedService<string>(serviceName).Should().Be(connectionString);
    }

    [TestMethod]
    public void AddNamedConnectionString_WithNullServices_ThrowsArgumentNullException()
    {
        // Arrange
        IConfiguration configuration = CreateConfiguration("primary", "Server=test;");

        // Act
        Action action = () => DataConfigurationExtensions.AddNamedConnectionString(null!, configuration, "primary", "database");

        // Assert
        action.Should().ThrowExactly<ArgumentNullException>()
            .Which.ParamName.Should().Be("services");
    }

    [TestMethod]
    public void AddNamedConnectionString_WithNullConfiguration_ThrowsArgumentNullException()
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();

        // Act
        Action action = () => services.AddNamedConnectionString(null!, "primary", "database");

        // Assert
        action.Should().ThrowExactly<ArgumentNullException>()
            .Which.ParamName.Should().Be("configuration");
    }

    [TestMethod]
    public void AddNamedConnectionString_WithNullConnectionName_ThrowsArgumentNullException()
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();
        IConfiguration configuration = CreateConfiguration("primary", "Server=test;");

        // Act
        Action action = () => services.AddNamedConnectionString(configuration, null!, "database");

        // Assert
        action.Should().ThrowExactly<ArgumentNullException>()
            .Which.ParamName.Should().Be("connectionName");
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void AddNamedConnectionString_WithWhitespaceConnectionName_ThrowsArgumentException(string connectionName)
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();
        IConfiguration configuration = CreateConfiguration("primary", "Server=test;");

        // Act
        Action action = () => services.AddNamedConnectionString(configuration, connectionName, "database");

        // Assert
        action.Should().ThrowExactly<ArgumentException>()
            .Which.ParamName.Should().Be("connectionName");
    }

    [TestMethod]
    public void AddNamedConnectionString_WithNullServiceName_ThrowsArgumentNullException()
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();
        IConfiguration configuration = CreateConfiguration("primary", "Server=test;");

        // Act
        Action action = () => services.AddNamedConnectionString(configuration, "primary", null!);

        // Assert
        action.Should().ThrowExactly<ArgumentNullException>()
            .Which.ParamName.Should().Be("serviceName");
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void AddNamedConnectionString_WithWhitespaceServiceName_ThrowsArgumentException(string serviceName)
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();
        IConfiguration configuration = CreateConfiguration("primary", "Server=test;");

        // Act
        Action action = () => services.AddNamedConnectionString(configuration, "primary", serviceName);

        // Assert
        action.Should().ThrowExactly<ArgumentException>()
            .Which.ParamName.Should().Be("serviceName");
    }

    [TestMethod]
    public void AddNamedConnectionString_WithMissingConnectionString_ThrowsInvalidOperationException()
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection().Build();

        // Act
        Action action = () => services.AddNamedConnectionString(configuration, "missing", "database");

        // Assert
        action.Should().ThrowExactly<InvalidOperationException>()
            .WithMessage("Connection string 'missing' is not configured.");
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void AddNamedConnectionString_WithWhitespaceConnectionString_ThrowsInvalidOperationException(string? connectionString)
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();
        IConfiguration configuration = CreateConfiguration("primary", connectionString);

        // Act
        Action action = () => services.AddNamedConnectionString(configuration, "primary", "database");

        // Assert
        action.Should().ThrowExactly<InvalidOperationException>()
            .WithMessage("Connection string 'primary' is not configured.");
    }

    #endregion

    [TestMethod]
    public async Task SecretRegistrationValidatesInputsBeforeLookup()
    {
        var services = new ServiceCollection();
        var provider = new Mock<ISecretProvider>(MockBehavior.Strict);
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => DataConfigurationExtensions.AddConnectionStringFromSecretAsync(null!, provider.Object, "db"));
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => services.AddConnectionStringFromSecretAsync(null!, "db"));
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => services.AddConnectionStringFromSecretAsync(provider.Object, null!));
        await Assert.ThrowsExactlyAsync<ArgumentException>(() => services.AddConnectionStringFromSecretAsync(provider.Object, " "));
        await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => services.AddConnectionStringFromSecretAsync(provider.Object, "db", new CancellationToken(true)));
        provider.VerifyNoOtherCalls();
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    public async Task MissingSecretLeavesCollectionUnchanged(string? value)
    {
        var services = new ServiceCollection();
        var provider = new Mock<ISecretProvider>();
        provider.Setup(p => p.GetAsync("db", default)).ReturnsAsync(value);
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => services.AddConnectionStringFromSecretAsync(provider.Object, "db"));
        Assert.AreEqual(0, services.Count);
    }

    [TestMethod]
    public async Task SecretRegistrationForwardsCancellationAndCommitsOnlyAfterSuccess()
    {
        using var source = new CancellationTokenSource();
        var services = new ServiceCollection();
        var provider = new Mock<ISecretProvider>(MockBehavior.Strict);
        var completion = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        provider.Setup(p => p.GetAsync("db", source.Token)).Returns(completion.Task);
        var registration = services.AddConnectionStringFromSecretAsync(provider.Object, "db", source.Token);
        Assert.AreEqual(0, services.Count);
        completion.SetResult("resolved");
        Assert.AreSame(services, await registration);
        using var container = services.BuildServiceProvider();
        Assert.AreEqual("resolved", container.GetRequiredService<string>());
        provider.Verify(p => p.GetAsync("db", source.Token), Times.Once);
    }

    private static IConfiguration CreateConfiguration(string connectionName, string? connectionString)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"ConnectionStrings:{connectionName}"] = connectionString
            })
            .Build();
    }
}
