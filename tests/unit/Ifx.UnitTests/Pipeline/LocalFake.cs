using System.Threading.Channels;

using vc.Ifx;
using vc.Ifx.Pipeline;
using vc.Ifx.Proxy;

namespace vc.Ifx.UnitTests.Pipeline;

internal sealed class LocalFake : ILocalDispatcher
{
    public Func<object, CancellationToken, Task<object?>> Call { get; set; } = (request, token) => Task.FromResult<object?>("ok");
    public Task<TResponse> DispatchAsync<TRequest, TResponse>(TRequest request) where TRequest : IRequest<TResponse> => DispatchAsync<TRequest, TResponse>(request, default);
    public async Task<TResponse> DispatchAsync<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken) where TRequest : IRequest<TResponse> =>
        (TResponse)(await Call(request, cancellationToken))!;
}
