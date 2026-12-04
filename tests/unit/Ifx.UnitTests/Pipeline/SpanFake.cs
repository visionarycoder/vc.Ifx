using System.Threading.Channels;

using vc.Ifx;
using vc.Ifx.Pipeline;
using vc.Ifx.Proxy;

namespace vc.Ifx.UnitTests.Pipeline;

internal sealed class SpanFake : ISpan
{
    public Dictionary<string, string> Tags { get; } = [];
    public int Ends { get; private set; }
    public int Disposals { get; private set; }
    public void SetTag(string key, string value) => Tags[key] = value;
    public void End() => Ends++;
    public void Dispose() => Disposals++;
}
