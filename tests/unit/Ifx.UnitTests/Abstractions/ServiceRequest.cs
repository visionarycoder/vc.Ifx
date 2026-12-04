using Microsoft.Extensions.Logging.Abstractions;

namespace vc.Ifx.UnitTests.Abstractions;

public class ServiceRequest : ComponentRequest
{
    public ServiceRequest() : base(NullLogger<ComponentRequest>.Instance)
    {
    }
}
