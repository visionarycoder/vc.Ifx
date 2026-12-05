using System.Threading.Channels;

using vc.Ifx;
using vc.Ifx.Pipeline;
using vc.Ifx.Proxy;

namespace vc.Ifx.UnitTests.Pipeline;

internal sealed class LegacyInterceptor : IInterceptor
{
    public int Order => 0;

    public Action? Before { get; set; }

    public Task<TResponse> InvokeAsync<TRequest, TResponse>(TRequest request, Func<TRequest, Task<TResponse>> next) where TRequest : IRequest<TResponse>
    {
        Before?.Invoke();
        return next(request);
    }
}
