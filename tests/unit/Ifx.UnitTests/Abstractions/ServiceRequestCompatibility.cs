using Microsoft.Extensions.Logging.Abstractions;

namespace vc.Ifx;

public class ServiceRequest : ComponentRequest
{
    public ServiceRequest() : base(NullLogger<ComponentRequest>.Instance)
    {
    }
}
