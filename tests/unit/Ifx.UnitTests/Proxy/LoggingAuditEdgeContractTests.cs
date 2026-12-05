using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using vc.Ifx.Hosting.AspNetCore.Proxies.Interceptors;
using vc.Ifx.Proxy;
using vc.Ifx.Proxy.Interceptors.Auditing;
using vc.Ifx.Proxy.Interceptors.Logging;
using vc.Ifx.Proxy.Interceptors.Caching;
using vc.Ifx.Proxy.Interceptors.Security;

namespace vc.Ifx.UnitTests.Proxy;

[TestClass]
public sealed class LoggingAuditEdgeContractTests
{
    [TestMethod]
    public async Task CacheHitAuditingRunsAfterAuthorizationAndRecordsEachOptedInCallOnce()
    {
        var response = ProxyResponse<string>.Success("cached");
        var cache = new Mock<IProxyCache>();
        cache.SetupSequence(provider => provider.GetAsync<string>("key", It.IsAny<CancellationToken>()))
            .ReturnsAsync(response).ReturnsAsync(response).ReturnsAsync((ProxyResponse<string>?)null);
        var key = new Mock<ICacheKeyProvider>();
        key.Setup(provider => provider.GenerateKey(It.IsAny<ProxyContext>())).Returns("key");
        var policy = new Mock<ICachePolicyProvider>();
        policy.Setup(provider => provider.GetPolicy(It.IsAny<ProxyContext>())).Returns(new CachePolicy());
        policy.Setup(provider => provider.ShouldCache(It.IsAny<ProxyContext>())).Returns(true);
        var authorization = new Mock<IProxyAuthorizationPolicy>();
        authorization.Setup(provider => provider.IsAuthorizedAsync(It.IsAny<ProxyContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProxyContext context, CancellationToken _) => context.OperationName != "denied");
        var sink = new Mock<IAuditSink>();
        var transport = new Mock<IProxyTransport>();
        transport.Setup(item => item.SendCoreAsync<string>(It.IsAny<ProxyContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ProxyResponse<string>.Success("transport"));
        var services = new ServiceCollection();
        services.AddSingleton(cache.Object).AddSingleton(key.Object).AddSingleton(policy.Object)
            .AddSingleton(authorization.Object).AddSingleton(sink.Object).AddInterceptor<SecurityInterceptor>()
            .AddCachingInterceptor().AddCacheHitAuditing().AddCacheHitAuditing();
        using var provider = services.BuildServiceProvider();
        var pipeline = new DefaultProxyPipeline(provider.GetServices<IInterceptor>(), transport.Object);

        Assert.IsFalse((await pipeline.SendAsync<string>(new ProxyContext { OperationName = "denied", AuditCacheHits = true })).IsSuccess);
        Assert.AreSame(response, await pipeline.SendAsync<string>(new ProxyContext()));
        sink.Verify(item => item.WriteAsync(It.IsAny<AuditRecord>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.AreSame(response, await pipeline.SendAsync<string>(new ProxyContext { AuditCacheHits = true }));
        sink.Verify(item => item.WriteAsync(It.IsAny<AuditRecord>(), It.IsAny<CancellationToken>()), Times.Once);
        Assert.IsTrue((await pipeline.SendAsync<string>(new ProxyContext { AuditCacheHits = true })).IsSuccess);
        sink.Verify(item => item.WriteAsync(It.IsAny<AuditRecord>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        transport.Verify(item => item.SendCoreAsync<string>(It.IsAny<ProxyContext>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task CancellationIsRecordedWithoutReplacingTheOriginalException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new LoggingInterceptor(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => new TimingInterceptor(null!));
        foreach (IInterceptor interceptor in new IInterceptor[]
        {
            new LoggingInterceptor(NullLogger<LoggingInterceptor>.Instance),
            new TimingInterceptor(NullLogger<TimingInterceptor>.Instance)
        })
        {
            Assert.IsTrue(interceptor.Order > 0);
            using var cancellation = new CancellationTokenSource();
            var context = new ProxyContext();
            var error = new OperationCanceledException(cancellation.Token);
            var actual = await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => interceptor.InvokeAsync<int>(context,
                (call, token) => { cancellation.Cancel(); throw error; }, cancellation.Token));
            Assert.AreSame(error, actual);
            if (interceptor is LoggingInterceptor)
            {
                Assert.AreEqual("Warning", context.Metadata["LogLevel"]);
                Assert.AreEqual("OperationCanceled", context.Metadata["ExceptionType"]);
            }
            else Assert.IsTrue(context.Metadata.ContainsKey("EndTime"));
        }
        var logger = new Mock<ILogger<TimingInterceptor>>();
        var timing = new TimingInterceptor(logger.Object) { CriticalOperationThresholdMs = 0 };
        await timing.InvokeAsync<int>(new(), (context, token) => Task.FromResult(ProxyResponse<int>.Success(1)));
        logger.Verify(x => x.Log(LogLevel.Error, It.IsAny<EventId>(), It.IsAny<It.IsAnyType>(), It.IsAny<Exception?>(), It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
        var failure = ProxyResponse<int>.Failure("failed");
        Assert.AreSame(failure, await timing.InvokeAsync<int>(new(), (context, token) => Task.FromResult(failure)));
    }

    [TestMethod]
    public async Task AuditFallbackCorrelationAndSinkEnumerationFailurePreserveBusinessFailure()
    {
        foreach (object? correlation in new object?[] { null, new NullString() })
        {
            AuditRecord? record = null;
            var sink = new Mock<IAuditSink>();
            sink.Setup(x => x.WriteAsync(It.IsAny<AuditRecord>(), It.IsAny<CancellationToken>()))
                .Callback<AuditRecord, CancellationToken>((value, token) => record = value).Returns(Task.CompletedTask);
            var context = new ProxyContext();
            context.Items["CorrelationId"] = correlation!;
            await new AuditingInterceptor(NullLogger<AuditingInterceptor>.Instance, [sink.Object])
                .InvokeAsync<int>(context, (call, token) => Task.FromResult(ProxyResponse<int>.Success(1)));
            Assert.IsNotNull(record);
            Assert.IsTrue(Guid.TryParse(record.CorrelationId, out var id));
        }
        var sinks = new Mock<IEnumerable<IAuditSink>>();
        sinks.Setup(x => x.GetEnumerator()).Throws(new InvalidOperationException("enumeration"));
        var logger = new Mock<ILogger<AuditingInterceptor>>();
        var error = new InvalidOperationException("business");
        var actual = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => new AuditingInterceptor(logger.Object, sinks.Object)
            .InvokeAsync<int>(new(), (context, token) => throw error));
        Assert.AreSame(error, actual);
        logger.Verify(x => x.Log(LogLevel.Warning, It.IsAny<EventId>(), It.IsAny<It.IsAnyType>(), It.IsAny<Exception?>(), It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    private sealed class NullString { public override string? ToString() => null; }
}
