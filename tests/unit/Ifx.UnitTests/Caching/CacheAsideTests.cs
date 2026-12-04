using vc.Ifx.Caching;

namespace vc.Ifx.UnitTests.Caching;

[TestClass]
public sealed class CacheAsideTests
{
    [TestMethod]
    public async Task CachedNullSkipsCreationAndPublication()
    {
        var result = await CacheAside.GetOrCreateAsync<string?>(Task.FromResult<(bool, string?)>((true, null)),
            _ => throw new AssertFailedException(), (_, _) => throw new AssertFailedException(), default);
        Assert.IsTrue(result.Hit);
        Assert.IsNull(result.Value);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task CancellationAfterLookupOrCreationPreventsPublication(bool cancelDuringLookup)
    {
        using var source = new CancellationTokenSource();
        if (cancelDuringLookup) source.Cancel();
        int calls = 0;
        await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => CacheAside.GetOrCreateAsync(
            Task.FromResult((false, 0)), token =>
            {
                calls++;
                Assert.AreEqual(source.Token, token);
                source.Cancel();
                return Task.FromResult(7);
            }, (_, _) => throw new AssertFailedException(), source.Token));
        Assert.AreEqual(cancelDuringLookup ? 0 : 1, calls);
    }
}
