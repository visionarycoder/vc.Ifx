using System.Threading.Channels;

using vc.Ifx;
using vc.Ifx.Pipeline;
using vc.Ifx.Proxy;

namespace vc.Ifx.UnitTests.Pipeline;

internal sealed class LegacyRemote : IRemoteDispatcher
{
    public EndpointResolution? Endpoint { get; private set; }
    public Task<TResponse> DispatchAsync<TRequest, TResponse>(TRequest request, EndpointResolution endpoint) where TRequest : IRequest<TResponse>
    {
        Endpoint = endpoint;
        return Task.FromResult(default(TResponse)!);
    }
}
