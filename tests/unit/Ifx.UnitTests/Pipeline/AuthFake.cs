using System.Threading.Channels;

using vc.Ifx;
using vc.Ifx.Pipeline;
using vc.Ifx.Proxy;

namespace vc.Ifx.UnitTests.Pipeline;

internal sealed class AuthFake : IAuthorizationService
{
    public Action<object>? Authorize { get; set; }
    public Task AuthorizeAsync(object request) { Authorize?.Invoke(request); return Task.CompletedTask; }
}
