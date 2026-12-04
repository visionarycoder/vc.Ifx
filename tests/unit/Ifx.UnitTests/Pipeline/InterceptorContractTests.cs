using Microsoft.Extensions.DependencyInjection;
using vc.Ifx.Proxy;
using vc.Ifx.Proxy.Interceptors;

namespace vc.Ifx.UnitTests.Pipeline;

[TestClass]
public sealed class InterceptorContractTests
{
    [TestMethod]
    public async Task DefaultPolicyForwardsBothPathsAndTheExactCancellationToken()
    {
        IInterceptor policy = new PassThrough();
        Assert.AreEqual(0, policy.Order);
        Assert.IsFalse(policy.HandlesRequestResilience);
        using var source = new CancellationTokenSource();
        var context = new ProxyContext();
        var request = new ReadQuery();
        var response = ProxyResponse<string>.Success("ok");
        Assert.AreSame(response, await policy.InvokeAsync<string>(context, (item, token) =>
        {
            Assert.AreSame(context, item);
            Assert.AreEqual(source.Token, token);
            return Task.FromResult(response);
        }, source.Token));
        var ordered = new OrderedInterceptor<IInterceptor>(policy, -1);
        Assert.IsFalse(ordered.HandlesRequestResilience);
        Assert.AreEqual("direct", await ordered.InvokeAsync<ReadQuery, string?>(request, _ => Task.FromResult<string?>("direct")));
        Assert.AreEqual("typed", await ordered.InvokeAsync<ReadQuery, string?>(request, (item, token) =>
        {
            Assert.AreSame(request, item);
            Assert.AreEqual(source.Token, token);
            return Task.FromResult<string?>("typed");
        }, source.Token));
        source.Cancel();
        await Assert.ThrowsExactlyAsync<OperationCanceledException>(() =>
            policy.InvokeAsync<string>(context, (_, _) => throw new AssertFailedException(), source.Token));
    }

    [TestMethod]
    public void DefaultPolicyRejectsInvalidContinuations()
    {
        IInterceptor policy = new PassThrough();
        Assert.ThrowsExactly<ArgumentNullException>(() => new OrderedInterceptor<IInterceptor>(null!, 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => policy.InvokeAsync<string>(null!, (_, _) => throw new AssertFailedException()));
        Assert.ThrowsExactly<ArgumentNullException>(() => policy.InvokeAsync<string>(new ProxyContext(), null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => policy.InvokeAsync<ReadQuery, string?>(null!, _ => throw new AssertFailedException()));
        Assert.ThrowsExactly<ArgumentNullException>(() => policy.InvokeAsync<ReadQuery, string?>(new ReadQuery(), null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => InterceptorServiceCollectionExtensions.AddInterceptor<PassThrough>(null!));
    }

    [TestMethod]
    public void DuplicateRegistrationKeepsOneScopedInstanceAndPreservesOtherPolicies()
    {
        var services = new ServiceCollection();
        services.AddInterceptor<PassThrough>(ServiceLifetime.Scoped).AddInterceptor<PassThrough>().AddInterceptor<Second>();
        using var root = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        using var first = root.CreateScope();
        using var second = root.CreateScope();
        var policies = first.ServiceProvider.GetServices<IInterceptor>().ToArray();
        Assert.AreEqual(2, policies.Length);
        Assert.IsInstanceOfType<PassThrough>(policies[0]);
        Assert.IsInstanceOfType<Second>(policies[1]);
        Assert.AreSame(policies[0], first.ServiceProvider.GetServices<IInterceptor>().First());
        Assert.AreNotSame(policies[0], second.ServiceProvider.GetServices<IInterceptor>().First());
    }

    public sealed class PassThrough : IInterceptor { }

    public sealed class Second : IInterceptor { }
}
