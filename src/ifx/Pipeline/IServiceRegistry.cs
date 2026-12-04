

namespace vc.Ifx.Pipeline;

public interface IServiceRegistry
{
    ServiceEntry? Lookup(Type requestType);
}