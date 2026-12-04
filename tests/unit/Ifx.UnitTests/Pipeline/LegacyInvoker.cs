using System.Threading.Channels;

using vc.Ifx;
using vc.Ifx.Pipeline;
using vc.Ifx.Proxy;

namespace vc.Ifx.UnitTests.Pipeline;

internal sealed class LegacyInvoker : IInvoker
{
    public Task<TResponse> InvokeAsync<TRequest, TResponse>(TRequest request) where TRequest : IRequest<TResponse> => Task.FromResult(default(TResponse)!);
}
