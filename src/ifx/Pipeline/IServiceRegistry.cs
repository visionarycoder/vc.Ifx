using vc.Ifx.Pipeline.Routing;

namespace vc.Ifx.Pipeline;

public interface IServiceRegistry
{
    ServiceEntry? Lookup(Type requestType);
}