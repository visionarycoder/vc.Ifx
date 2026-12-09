namespace vc.Ifx.UnitTests;

/// <summary>
/// Unit tests for FrameworkConstants to ensure all constants have correct values.
/// </summary>
[TestClass]
public class FrameworkConstantsTests
{
    #region Main Constants Tests

    [TestMethod]
    public void Version_ShouldHaveCorrectValue()
    {
        // Assert
        typeof(GlobalConstants).Assembly.GetName().Version.Should().Be(Version.Parse($"{GlobalConstants.Version}.0"));
    }

    [TestMethod]
    public void ConfigurationSection_ShouldHaveCorrectValue()
    {
        // Assert
        GlobalConstants.ConfigurationSection.Should().Be("vc.IfxFramework");
    }

    #endregion

    #region Timeouts Constants Tests

    [TestMethod]
    public void TimeoutsDefaults_ShouldHaveCorrectValues()
    {
        // Assert
        GlobalConstants.Timeouts.DefaultHttpTimeoutSeconds.Should().Be(30);
        GlobalConstants.Timeouts.DefaultDatabaseTimeoutSeconds.Should().Be(30);
        GlobalConstants.Timeouts.DefaultCacheExpirationMinutes.Should().Be(15);
    }

    [TestMethod]
    public void TimeoutsConstants_ShouldBePositiveValues()
    {
        // Assert
        GlobalConstants.Timeouts.DefaultHttpTimeoutSeconds.Should().BePositive();
        GlobalConstants.Timeouts.DefaultDatabaseTimeoutSeconds.Should().BePositive();
        GlobalConstants.Timeouts.DefaultCacheExpirationMinutes.Should().BePositive();
    }

    #endregion

    #region Headers Constants Tests

    [TestMethod]
    public void HeaderNames_ShouldHaveCorrectValues()
    {
        // Assert
        GlobalConstants.Headers.CorrelationId.Should().Be("X-Correlation-ID");
        GlobalConstants.Headers.RequestId.Should().Be("X-Request-ID");
        GlobalConstants.Headers.UserContext.Should().Be("X-User-Context");
        GlobalConstants.Headers.ApiVersion.Should().Be("Api-Version");
    }

    [TestMethod]
    public void HeaderNames_ShouldNotBeNullOrEmpty()
    {
        // Assert
        GlobalConstants.Headers.CorrelationId.Should().NotBeNullOrWhiteSpace();
        GlobalConstants.Headers.RequestId.Should().NotBeNullOrWhiteSpace();
        GlobalConstants.Headers.UserContext.Should().NotBeNullOrWhiteSpace();
        GlobalConstants.Headers.ApiVersion.Should().NotBeNullOrWhiteSpace();
    }

    [TestMethod]
    public void HeaderNames_ShouldFollowHTTPHeaderConventions()
    {
        // Assert - Headers should contain hyphens and follow standard HTTP header naming
        GlobalConstants.Headers.CorrelationId.Should().Contain("-");
        GlobalConstants.Headers.RequestId.Should().Contain("-");
        GlobalConstants.Headers.UserContext.Should().Contain("-");
        GlobalConstants.Headers.ApiVersion.Should().Contain("-");
    }

    #endregion

    #region Logging Constants Tests

    [TestMethod]
    public void LoggingTemplate_ShouldHaveCorrectValue()
    {
        // Arrange
        string expectedTemplate = "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] [{SourceContext}] {Message:lj}{NewLine}{Exception}";

        // Assert
        GlobalConstants.Logging.DefaultTemplate.Should().Be(expectedTemplate);
    }

    [TestMethod]
    public void LoggingPropertyNames_ShouldHaveCorrectValues()
    {
        // Assert
        GlobalConstants.Logging.CorrelationIdProperty.Should().Be("CorrelationId");
        GlobalConstants.Logging.RequestIdProperty.Should().Be("RequestId");
        GlobalConstants.Logging.UserIdProperty.Should().Be("UserId");
    }

    [TestMethod]
    public void LoggingPropertyNames_ShouldNotBeNullOrEmpty()
    {
        // Assert
        GlobalConstants.Logging.CorrelationIdProperty.Should().NotBeNullOrWhiteSpace();
        GlobalConstants.Logging.RequestIdProperty.Should().NotBeNullOrWhiteSpace();
        GlobalConstants.Logging.UserIdProperty.Should().NotBeNullOrWhiteSpace();
    }

    [TestMethod]
    public void LoggingTemplate_ShouldContainRequiredPlaceholders()
    {
        // Arrange
        string template = GlobalConstants.Logging.DefaultTemplate;

        // Assert - Template should contain standard structured logging placeholders
        template.Should().Contain("{Timestamp");
        template.Should().Contain("{Level");
        template.Should().Contain("{SourceContext}");
        template.Should().Contain("{Message");
        template.Should().Contain("{NewLine}");
        template.Should().Contain("{Exception}");
    }

    #endregion

    #region Integration Tests

    [TestMethod]
    public void AllConstants_ShouldBeAccessible()
    {
        // This test ensures all nested classes and their constants are accessible
        // If compilation succeeds, the test passes

        // Main constants
        string version = GlobalConstants.Version;
        string configSection = GlobalConstants.ConfigurationSection;

        // Timeout constants
        int httpTimeout = GlobalConstants.Timeouts.DefaultHttpTimeoutSeconds;
        int dbTimeout = GlobalConstants.Timeouts.DefaultDatabaseTimeoutSeconds;
        int cacheTimeout = GlobalConstants.Timeouts.DefaultCacheExpirationMinutes;

        // Header constants
        string correlationHeader = GlobalConstants.Headers.CorrelationId;
        string requestHeader = GlobalConstants.Headers.RequestId;
        string userHeader = GlobalConstants.Headers.UserContext;
        string versionHeader = GlobalConstants.Headers.ApiVersion;

        // Logging constants
        string template = GlobalConstants.Logging.DefaultTemplate;
        string correlationProp = GlobalConstants.Logging.CorrelationIdProperty;
        string requestProp = GlobalConstants.Logging.RequestIdProperty;
        string userProp = GlobalConstants.Logging.UserIdProperty;

        // Assert that all values are not null (compilation test)
        version.Should().NotBeNull();
        configSection.Should().NotBeNull();
        httpTimeout.Should().BeGreaterThan(0);
        dbTimeout.Should().BeGreaterThan(0);
        cacheTimeout.Should().BeGreaterThan(0);
        correlationHeader.Should().NotBeNull();
        requestHeader.Should().NotBeNull();
        userHeader.Should().NotBeNull();
        versionHeader.Should().NotBeNull();
        template.Should().NotBeNull();
        correlationProp.Should().NotBeNull();
        requestProp.Should().NotBeNull();
        userProp.Should().NotBeNull();
    }

    #endregion
}
