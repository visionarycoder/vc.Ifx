using System.Threading.Channels;

using vc.Ifx;
using vc.Ifx.Caching;
using vc.Ifx.Pipeline;
using vc.Ifx.Proxy;

namespace vc.Ifx.UnitTests.Pipeline;

internal sealed class CacheFake : ICache
{
    public bool Hit { get; set; }
    public object? Value { get; set; }
    public string? Key { get; private set; }
    public TimeSpan Ttl { get; private set; }
    public int Reads { get; private set; }
    public int Writes { get; private set; }
    public Action? OnRead { get; set; }
    public Exception? WriteFailure { get; set; }
    public Task<(bool Hit, T value)> TryGetAsync<T>(string key)
    {
        Reads++;
        Key = key;
        OnRead?.Invoke();
        return Task.FromResult((Hit, (T)Value!));
    }
    public Task SetAsync<T>(string key, T value, TimeSpan ttl)
    {
        if (WriteFailure is not null) throw WriteFailure;
        Key = key; Value = value; Ttl = ttl; Writes++;
        return Task.CompletedTask;
    }
}
