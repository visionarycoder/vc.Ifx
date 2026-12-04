using System.Threading.Channels;

using vc.Ifx;
using vc.Ifx.Pipeline;
using vc.Ifx.Proxy;

namespace vc.Ifx.UnitTests.Pipeline;

internal sealed class ResolverFake : IEndpointResolver
{
    public EndpointResolution Endpoint { get; set; } = new(true);
    public int Calls { get; private set; }
    public EndpointResolution Resolve(Type requestType) { Calls++; return Endpoint; }
}
