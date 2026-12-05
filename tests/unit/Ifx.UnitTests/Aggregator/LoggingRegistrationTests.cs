using Microsoft.Extensions.DependencyInjection;
using vc.Ifx.Proxy;
using vc.Ifx.Proxy.Interceptors.Logging;
using vc.Ifx.Proxy.Interceptors.Observability;
using LoggingRegistration = vc.Ifx.Proxy.Interceptors.Logging.LoggingInterceptorExtensions;

namespace vc.Ifx.UnitTests.Aggregator;

[TestClass]
public sealed class LoggingRegistrationTests
{
    [TestMethod]
    public void ConfiguredLoggingIncludesBothInterceptorsAndSnapshotsThresholds()
    {
        var services = Services();
        vc.Ifx.Logging.LoggingOptions? captured = null;
        Assert.AreSame(services, LoggingRegistration.AddLoggingInterceptors(services, options =>
        {
            Assert.IsTrue(options.EnableStandardLogging);
            Assert.IsTrue(options.EnableTiming);
            Assert.AreEqual(1000L, options.SlowOperationThresholdMs);
            Assert.AreEqual(5000L, options.CriticalOperationThresholdMs);
            options.SlowOperationThresholdMs = 10;
            options.CriticalOperationThresholdMs = 20;
            captured = options;
        }));
        captured!.SlowOperationThresholdMs = 30;
        using var provider = services.BuildServiceProvider();
        var interceptors = provider.GetServices<IInterceptor>().ToArray();
        Assert.AreEqual(2, interceptors.Length);
        Assert.IsInstanceOfType<LoggingInterceptor>(interceptors[0]);
        var timing = (TimingInterceptor)interceptors[1];
        Assert.AreEqual(10L, timing.SlowOperationThresholdMs);
        Assert.AreEqual(20L, timing.CriticalOperationThresholdMs);
    }

    [TestMethod]
    public void DisabledOptionsDoNotRegisterInterceptors()
    {
        var services = Services();
        LoggingRegistration.AddLoggingInterceptors(services, options =>
        {
            options.EnableStandardLogging = false;
            options.EnableTiming = false;
        });
        using var provider = services.BuildServiceProvider();
        Assert.AreEqual(0, provider.GetServices<IInterceptor>().Count());
    }

    [TestMethod]
    public void AddMethodsAreIdempotentPerImplementationAndPreserveOtherInterceptors()
    {
        var services = Services();
        services.AddLoggingInterceptor<NullLoggingInterceptor>();
        Assert.AreSame(services, LoggingRegistration.AddLoggingInterceptor(services));
        LoggingRegistration.AddLoggingInterceptor(services);
        Assert.AreSame(services, LoggingRegistration.AddTimingInterceptor(services, 12, 24));
        LoggingRegistration.AddTimingInterceptor(services, 15, 30);
        Assert.AreSame(services, LoggingRegistration.AddLoggingInterceptor<NullLoggingInterceptor>(services));
        using var provider = services.BuildServiceProvider();
        var interceptors = provider.GetServices<IInterceptor>().ToArray();
        Assert.AreEqual(3, interceptors.Length);
        Assert.IsInstanceOfType<NullLoggingInterceptor>(interceptors[0]);
        var timing = interceptors.OfType<TimingInterceptor>().Single();
        Assert.AreEqual(12L, timing.SlowOperationThresholdMs);
        Assert.AreEqual(24L, timing.CriticalOperationThresholdMs);
        Assert.AreSame(timing, provider.GetServices<IInterceptor>().OfType<TimingInterceptor>().Single());
    }

    [TestMethod]
    public void NullRegistrationArgumentsAreRejected()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => LoggingRegistration.AddLoggingInterceptor(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => LoggingRegistration.AddTimingInterceptor(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => LoggingRegistration.AddLoggingInterceptor<NullLoggingInterceptor>(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => LoggingRegistration.AddLoggingInterceptors(null!, options => { }));
        Assert.ThrowsExactly<ArgumentNullException>(() => LoggingRegistration.AddLoggingInterceptors(new ServiceCollection(), null!));
    }

    private static ServiceCollection Services()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        return services;
    }
}
