using System.Threading.Channels;

using vc.Ifx;
using vc.Ifx.Pipeline;
using vc.Ifx.Proxy;

namespace vc.Ifx.UnitTests.Pipeline;

internal sealed class TracerFake : ITracer
{
    public SpanFake Span { get; } = new();
    public string? Name { get; private set; }
    public ISpan StartSpan(string name) { Name = name; return Span; }
}
