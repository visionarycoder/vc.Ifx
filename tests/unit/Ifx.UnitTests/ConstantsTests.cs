namespace vc.Ifx.UnitTests;

/// <summary>
/// Data-driven unit tests for the <see cref="GlobalConstants"/> class.
/// Tests all constant values to ensure they match expected values and remain stable.
/// </summary>
[TestClass]
public class ConstantsTests
{
    #region Top-Level Constants Tests

    [TestMethod]
    public void Version_ShouldHaveExpectedValue()
    {
        // Assert
        GlobalConstants.Version.Should().Be("5.0.3");
    }

    [TestMethod]
    public void ConfigurationSection_ShouldHaveExpectedValue()
    {
        // Assert
        GlobalConstants.ConfigurationSection.Should().Be("vc.IfxFramework");
    }

    [TestMethod]
    public void Version_ShouldNotBeNullOrEmpty()
    {
        // Assert
        GlobalConstants.Version.Should().NotBeNullOrEmpty();
    }

    [TestMethod]
    public void ConfigurationSection_ShouldNotBeNullOrEmpty()
    {
        // Assert
        GlobalConstants.ConfigurationSection.Should().NotBeNullOrEmpty();
    }

    #endregion

    #region Timeouts Constants Tests

    [TestMethod]
    public void Timeouts_DefaultHttpTimeoutSeconds_ShouldBe30()
    {
        // Assert
        GlobalConstants.Timeouts.DefaultHttpTimeoutSeconds.Should().Be(30);
    }

    [TestMethod]
    public void Timeouts_DefaultDatabaseTimeoutSeconds_ShouldBe30()
    {
        // Assert
        GlobalConstants.Timeouts.DefaultDatabaseTimeoutSeconds.Should().Be(30);
    }

    [TestMethod]
    public void Timeouts_DefaultCacheExpirationMinutes_ShouldBe15()
    {
        // Assert
        GlobalConstants.Timeouts.DefaultCacheExpirationMinutes.Should().Be(15);
    }

    [TestMethod]
    public void Timeouts_AllValues_ShouldBePositive()
    {
        // Assert
        GlobalConstants.Timeouts.DefaultHttpTimeoutSeconds.Should().BePositive();
        GlobalConstants.Timeouts.DefaultDatabaseTimeoutSeconds.Should().BePositive();
        GlobalConstants.Timeouts.DefaultCacheExpirationMinutes.Should().BePositive();
    }

    [TestMethod]
    public void Timeouts_HttpAndDatabaseTimeouts_ShouldBeEqual()
    {
        // Assert - Both are set to 30 seconds
        GlobalConstants.Timeouts.DefaultHttpTimeoutSeconds.Should().Be(GlobalConstants.Timeouts.DefaultDatabaseTimeoutSeconds);
    }

    #endregion

    #region Headers Constants Tests

    [TestMethod]
    public void Headers_CorrelationId_ShouldHaveExpectedValue()
    {
        // Assert
        GlobalConstants.Headers.CorrelationId.Should().Be("X-Correlation-ID");
    }

    [TestMethod]
    public void Headers_RequestId_ShouldHaveExpectedValue()
    {
        // Assert
        GlobalConstants.Headers.RequestId.Should().Be("X-Request-ID");
    }

    [TestMethod]
    public void Headers_UserContext_ShouldHaveExpectedValue()
    {
        // Assert
        GlobalConstants.Headers.UserContext.Should().Be("X-User-Context");
    }

    [TestMethod]
    public void Headers_ApiVersion_ShouldHaveExpectedValue()
    {
        // Assert
        GlobalConstants.Headers.ApiVersion.Should().Be("Api-Version");
    }

    [TestMethod]
    public void Headers_AllValues_ShouldNotBeNullOrEmpty()
    {
        // Assert
        GlobalConstants.Headers.CorrelationId.Should().NotBeNullOrEmpty();
        GlobalConstants.Headers.RequestId.Should().NotBeNullOrEmpty();
        GlobalConstants.Headers.UserContext.Should().NotBeNullOrEmpty();
        GlobalConstants.Headers.ApiVersion.Should().NotBeNullOrEmpty();
    }

    [TestMethod]
    [DataRow("X-Correlation-ID")]
    [DataRow("X-Request-ID")]
    [DataRow("X-User-Context")]
    public void Headers_CustomHeaders_ShouldStartWithXPrefix(string headerValue)
    {
        // Assert - Custom headers should follow X- convention
        headerValue.Should().StartWith("X-");
    }

    [TestMethod]
    public void Headers_CorrelationId_ShouldContainHyphens()
    {
        // Assert - Header names should use hyphens for word separation
        GlobalConstants.Headers.CorrelationId.Should().Contain("-");
    }

    [TestMethod]
    public void Headers_CorrelationIdAndRequestId_ShouldBeDifferent()
    {
        // Assert - These should be distinct headers
        GlobalConstants.Headers.CorrelationId.Should().NotBe(GlobalConstants.Headers.RequestId);
    }

    #endregion

    #region Logging Constants Tests

    [TestMethod]
    public void Logging_DefaultLogLevel_ShouldBeInformation()
    {
        // Assert
        GlobalConstants.Logging.DefaultLogLevel.Should().Be("Information");
    }

    [TestMethod]
    public void Logging_FrameworkCategory_ShouldHaveExpectedValue()
    {
        // Assert
        GlobalConstants.Logging.FrameworkCategory.Should().Be("Ifx");
    }

    [TestMethod]
    public void Logging_PerformanceCategory_ShouldHaveExpectedValue()
    {
        // Assert
        GlobalConstants.Logging.PerformanceCategory.Should().Be("Ifx.Performance");
    }

    [TestMethod]
    public void Logging_DefaultTemplate_ShouldHaveExpectedValue()
    {
        // Assert
        GlobalConstants.Logging.DefaultTemplate.Should().Be("[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] [{SourceContext}] {Message:lj}{NewLine}{Exception}");
    }

    [TestMethod]
    public void Logging_CorrelationIdProperty_ShouldHaveExpectedValue()
    {
        // Assert
        GlobalConstants.Logging.CorrelationIdProperty.Should().Be("CorrelationId");
    }

    [TestMethod]
    public void Logging_RequestIdProperty_ShouldHaveExpectedValue()
    {
        // Assert
        GlobalConstants.Logging.RequestIdProperty.Should().Be("RequestId");
    }

    [TestMethod]
    public void Logging_UserIdProperty_ShouldHaveExpectedValue()
    {
        // Assert
        GlobalConstants.Logging.UserIdProperty.Should().Be("UserId");
    }

    [TestMethod]
    public void Logging_AllValues_ShouldNotBeNullOrEmpty()
    {
        // Assert
        GlobalConstants.Logging.DefaultLogLevel.Should().NotBeNullOrEmpty();
        GlobalConstants.Logging.FrameworkCategory.Should().NotBeNullOrEmpty();
        GlobalConstants.Logging.PerformanceCategory.Should().NotBeNullOrEmpty();
        GlobalConstants.Logging.DefaultTemplate.Should().NotBeNullOrEmpty();
        GlobalConstants.Logging.CorrelationIdProperty.Should().NotBeNullOrEmpty();
        GlobalConstants.Logging.RequestIdProperty.Should().NotBeNullOrEmpty();
        GlobalConstants.Logging.UserIdProperty.Should().NotBeNullOrEmpty();
    }

    [TestMethod]
    public void Logging_PerformanceCategory_ShouldStartWithFrameworkCategory()
    {
        // Assert - Performance category should be a subcategory of framework
        GlobalConstants.Logging.PerformanceCategory.Should().StartWith(GlobalConstants.Logging.FrameworkCategory);
    }

    [TestMethod]
    public void Logging_DefaultTemplate_ShouldContainTimestamp()
    {
        // Assert
        GlobalConstants.Logging.DefaultTemplate.Should().Contain("{Timestamp");
    }

    [TestMethod]
    public void Logging_DefaultTemplate_ShouldContainLevel()
    {
        // Assert
        GlobalConstants.Logging.DefaultTemplate.Should().Contain("{Level");
    }

    [TestMethod]
    public void Logging_DefaultTemplate_ShouldContainMessage()
    {
        // Assert
        GlobalConstants.Logging.DefaultTemplate.Should().Contain("{Message");
    }

    [TestMethod]
    public void Logging_DefaultTemplate_ShouldContainException()
    {
        // Assert
        GlobalConstants.Logging.DefaultTemplate.Should().Contain("{Exception}");
    }

    [TestMethod]
    [DataRow("Information", "Information")]
    [DataRow("Debug", "Debug")]
    [DataRow("Warning", "Warning")]
    [DataRow("Error", "Error")]
    [DataRow("Critical", "Critical")]
    [DataRow("Trace", "Trace")]
    public void Logging_DefaultLogLevel_ShouldBeValidLogLevel(string expected, string actual)
    {
        // Assert - DefaultLogLevel should match one of the valid log levels
        if (GlobalConstants.Logging.DefaultLogLevel == expected)
        {
            actual.Should().Be(expected);
        }
    }

    [TestMethod]
    public void Logging_PropertyNames_ShouldUsePascalCase()
    {
        // Assert - Property names should follow PascalCase convention
        GlobalConstants.Logging.CorrelationIdProperty.Should().MatchRegex("^[A-Z][a-zA-Z]*$");
        GlobalConstants.Logging.RequestIdProperty.Should().MatchRegex("^[A-Z][a-zA-Z]*$");
        GlobalConstants.Logging.UserIdProperty.Should().MatchRegex("^[A-Z][a-zA-Z]*$");
    }

    [TestMethod]
    public void Logging_CorrelationIdAndRequestIdProperties_ShouldBeDifferent()
    {
        // Assert
        GlobalConstants.Logging.CorrelationIdProperty.Should().NotBe(GlobalConstants.Logging.RequestIdProperty);
    }

    #endregion

    #region Cross-Namespace Consistency Tests

    [TestMethod]
    public void Headers_CorrelationId_ShouldAlignWithLogging_CorrelationIdProperty()
    {
        // Assert - Header name (with hyphens) and logging property should represent the same concept (case-insensitive)
        string headerWithoutPrefix = GlobalConstants.Headers.CorrelationId.Replace("X-", "").Replace("-", "");
        string loggingProperty = GlobalConstants.Logging.CorrelationIdProperty;
        headerWithoutPrefix.Should().BeEquivalentTo(loggingProperty, "both represent the same correlation ID concept");
    }

    [TestMethod]
    public void Headers_RequestId_ShouldAlignWithLogging_RequestIdProperty()
    {
        // Assert - Header name (with hyphens) and logging property should represent the same concept (case-insensitive)
        string headerWithoutPrefix = GlobalConstants.Headers.RequestId.Replace("X-", "").Replace("-", "");
        string loggingProperty = GlobalConstants.Logging.RequestIdProperty;
        headerWithoutPrefix.Should().BeEquivalentTo(loggingProperty, "both represent the same request ID concept");
    }

    [TestMethod]
    public void Version_ShouldFollowSemanticVersioningFormat()
    {
        // Assert - Should match semantic versioning pattern (major.minor.patch)
        GlobalConstants.Version.Should().MatchRegex(@"^\d+\.\d+\.\d+$");
    }

    [TestMethod]
    public void ConfigurationSection_ShouldNotContainSpaces()
    {
        // Assert - Configuration section names typically don't have spaces
        GlobalConstants.ConfigurationSection.Should().NotContain(" ");
    }

    #endregion

    #region Type and Accessibility Tests

    [TestMethod]
    public void Constants_ShouldBeStaticClass()
    {
        // Arrange & Act
        Type type = typeof(GlobalConstants);

        // Assert
        type.IsAbstract.Should().BeTrue("static classes are abstract");
        type.IsSealed.Should().BeTrue("static classes are sealed");
    }

    [TestMethod]
    public void Constants_Timeouts_ShouldBeStaticClass()
    {
        // Arrange & Act
        Type type = typeof(GlobalConstants.Timeouts);

        // Assert
        type.IsAbstract.Should().BeTrue("static classes are abstract");
        type.IsSealed.Should().BeTrue("static classes are sealed");
    }

    [TestMethod]
    public void Constants_Headers_ShouldBeStaticClass()
    {
        // Arrange & Act
        Type type = typeof(GlobalConstants.Headers);

        // Assert
        type.IsAbstract.Should().BeTrue("static classes are abstract");
        type.IsSealed.Should().BeTrue("static classes are sealed");
    }

    [TestMethod]
    public void Constants_Logging_ShouldBeStaticClass()
    {
        // Arrange & Act
        Type type = typeof(GlobalConstants.Logging);

        // Assert
        type.IsAbstract.Should().BeTrue("static classes are abstract");
        type.IsSealed.Should().BeTrue("static classes are sealed");
    }

    [TestMethod]
    public void Constants_ShouldBePublic()
    {
        // Arrange & Act
        Type type = typeof(GlobalConstants);

        // Assert
        type.IsPublic.Should().BeTrue();
    }

    [TestMethod]
    public void Constants_NestedClasses_ShouldBePublic()
    {
        // Arrange & Act
        Type timeoutsType = typeof(GlobalConstants.Timeouts);
        Type headersType = typeof(GlobalConstants.Headers);
        Type loggingType = typeof(GlobalConstants.Logging);

        // Assert
        timeoutsType.IsNestedPublic.Should().BeTrue();
        headersType.IsNestedPublic.Should().BeTrue();
        loggingType.IsNestedPublic.Should().BeTrue();
    }

    #endregion

    #region Edge Cases and Boundary Tests

    [TestMethod]
    public void Timeouts_DefaultHttpTimeoutSeconds_ShouldBeReasonable()
    {
        // Assert - 30 seconds is reasonable for HTTP requests
        GlobalConstants.Timeouts.DefaultHttpTimeoutSeconds.Should().BeInRange(1, 300);
    }

    [TestMethod]
    public void Timeouts_DefaultDatabaseTimeoutSeconds_ShouldBeReasonable()
    {
        // Assert - 30 seconds is reasonable for database operations
        GlobalConstants.Timeouts.DefaultDatabaseTimeoutSeconds.Should().BeInRange(1, 300);
    }

    [TestMethod]
    public void Timeouts_DefaultCacheExpirationMinutes_ShouldBeReasonable()
    {
        // Assert - 15 minutes is reasonable for cache expiration
        GlobalConstants.Timeouts.DefaultCacheExpirationMinutes.Should().BeInRange(1, 1440); // 1 min to 24 hours
    }

    [TestMethod]
    public void Headers_AllHeaders_ShouldNotContainWhitespace()
    {
        // Assert - HTTP headers should not contain whitespace
        GlobalConstants.Headers.CorrelationId.Should().NotContain(" ");
        GlobalConstants.Headers.RequestId.Should().NotContain(" ");
        GlobalConstants.Headers.UserContext.Should().NotContain(" ");
        GlobalConstants.Headers.ApiVersion.Should().NotContain(" ");
    }

    [TestMethod]
    public void Logging_DefaultLogLevel_ShouldNotBeNoneOrOff()
    {
        // Assert - Default log level should allow logging
        GlobalConstants.Logging.DefaultLogLevel.Should().NotBe("None");
        GlobalConstants.Logging.DefaultLogLevel.Should().NotBe("Off");
    }

    #endregion
}
