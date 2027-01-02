using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Ifx.UnitTests.Abstractions;

[TestClass]
public sealed class ComponentResponseContractTests
{
    [TestMethod]
    public void ExistingCallersCanConstructTypedResponsesDirectly()
    {
        var response = new ComponentResponse<int>(success: true, value: 42);

        Assert.IsTrue(response.Success);
        Assert.AreEqual(42, response.Value);
    }

    [TestMethod]
    public void ContractOwnsTheConcreteResponseAndRetainsTheTypedOutcome()
    {
        var faults = new FaultCollection([new Fault("DIAGNOSTICS", "Secondary sink unavailable.")]);
        var response = new LookupResponse(true, "result", faults: faults) { Revision = 2 };

        Assert.AreEqual(2, response.Revision);
        Assert.AreEqual("result", response.Value);
        Assert.IsTrue(response.Success);
        Assert.AreSame(faults, response.FaultsCollection);
        Assert.AreSame(ErrorCollection.Empty, response.ErrorsCollection);
    }

    [TestMethod]
    public void FailedLookupPreservesErrorsAndAnAbsentValue()
    {
        var errors = new ErrorCollection([]);
        ComponentResponse<string> response = new LookupResponse(false, null, errors) { Revision = 1 };

        Assert.IsFalse(response.Success);
        Assert.IsNull(response.Value);
        Assert.AreSame(errors, response.ErrorsCollection);
        Assert.AreSame(FaultCollection.Empty, response.FaultsCollection);
    }

    private sealed class LookupResponse(
        bool success, string? value, ErrorCollection? errors = null, FaultCollection? faults = null)
        : ComponentResponse<string>(success, value, errors, faults)
    {
        public required int Revision { get; init; }
    }
}
