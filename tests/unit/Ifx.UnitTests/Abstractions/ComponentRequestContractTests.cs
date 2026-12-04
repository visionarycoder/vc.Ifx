using vc.Ifx.Component;
using Microsoft.Extensions.Logging.Abstractions;

namespace vc.Ifx.UnitTests.Abstractions;

[TestClass]
public sealed class ComponentRequestContractTests
{
    [TestMethod]
    public void GenericComponentRequestRemainsAnInheritableLoggerBackedMarker()
    {
        var request = new ComponentRequest<string>(NullLogger<ComponentRequest>.Instance);

        request.Should().BeAssignableTo<ComponentRequest>();
        request.Should().NotBeNull();
    }
}
