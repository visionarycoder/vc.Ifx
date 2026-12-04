using vc.Ifx.Identification;
using System.Text.RegularExpressions;
using vc.Ifx;

namespace vc.Ifx.UnitTests.Primitives;

[TestClass]
public sealed class IdentityContractTests
{
    private static readonly Guid ValidGuid = Guid.Parse("12345678-1234-1234-1234-123456789012");
    private static readonly Guid OtherGuid = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");

    [TestMethod]
    public void Constructor_WithGuid_ShouldStoreValue()
    {
        var identifier = new Identity<TestUser>(ValidGuid);

        identifier!.Value.Should().Be(ValidGuid);
        ((IPrimitiveValue)identifier).ValueType.Should().Be(typeof(Guid));
        ((IPrimitiveValue)identifier).BoxedValue.Should().Be(ValidGuid);
    }

    [TestMethod]
    public void Constructor_WithEmptyGuid_ShouldThrowArgumentException()
    {
        Action act = () => _ = new Identity<TestUser>(Guid.Empty);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Identity value cannot be empty*")
            .WithParameterName("value");
    }

    [TestMethod]
    public void FactoryMethods_ShouldCreateIdentitys()
    {
        Identity<TestUser> created = Identity<TestUser>.Create(ValidGuid);
        Identity<TestUser> random = Identity<TestUser>.NewRandom();
        Identity<TestUser> sequential = Identity<TestUser>.New();

        created.Value.Should().Be(ValidGuid);
        random.Value.Should().NotBe(Guid.Empty);
        sequential.Value.Should().NotBe(Guid.Empty);
        sequential.ToString()[14].Should().Be('7');
    }

    [TestMethod]
    public void Parse_WithValidText_ShouldReturnIdentity()
    {
        Identity<TestUser> identifier = Identity<TestUser>.Parse(ValidGuid.ToString("D"));

        identifier!.Value.Should().Be(ValidGuid);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("not-a-guid")]
    [DataRow("00000000-0000-0000-0000-000000000000")]
    public void Parse_WithInvalidText_ShouldThrowFormatException(string? text)
    {
        Action act = () => _ = Identity<TestUser>.Parse(text);

        act.Should().Throw<FormatException>().WithMessage("*Invalid identity value*");
    }

    [TestMethod]
    public void TryParse_WithValidText_ShouldReturnIdentity()
    {
        bool result = Identity<TestUser>.TryParse(ValidGuid.ToString("D"), out Identity<TestUser>? identifier);

        result.Should().BeTrue();
        identifier!.Value.Should().Be(ValidGuid);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("not-a-guid")]
    [DataRow("00000000-0000-0000-0000-000000000000")]
    public void TryParse_WithInvalidText_ShouldReturnFalse(string? text)
    {
        bool result = Identity<TestUser>.TryParse(text, out Identity<TestUser>? identifier);

        result.Should().BeFalse();
        identifier.Should().BeNull();
    }

    [TestMethod]
    public void ConversionAndFormattingMembers_ShouldExposeInvariantGuid()
    {
        var identifier = new Identity<TestUser>(ValidGuid);
        Guid value = (Guid)identifier;

        value.Should().Be(ValidGuid);
        identifier.ToString().Should().Be("12345678-1234-1234-1234-123456789012");
        Regex.IsMatch(identifier.ToString(), "^[0-9a-f-]{36}$").Should().BeTrue();
    }

    [TestMethod]
    public void EqualityMembers_ShouldCompareValue()
    {
        var left = new Identity<TestUser>(ValidGuid);
        var same = new Identity<TestUser>(ValidGuid);
        var different = new Identity<TestUser>(OtherGuid);

        left.Equals(same).Should().BeTrue();
        left.Equals((object)same).Should().BeTrue();
        left.GetHashCode().Should().Be(same.GetHashCode());
        (left == same).Should().BeTrue();
        (left != same).Should().BeFalse();
        left.Equals(different).Should().BeFalse();
        left.Equals((object)different).Should().BeFalse();
        left.Equals("not-an-identifier").Should().BeFalse();
        (left == different).Should().BeFalse();
        (left != different).Should().BeTrue();
    }

    [TestMethod]
    public void PrimitiveInterfaces_ShouldExposeTypedValue()
    {
        IPrimitiveValue primitive = new Identity<TestUser>(ValidGuid);
        IPrimitiveValue<Guid> typedPrimitive = new Identity<TestUser>(ValidGuid);

        primitive.ValueType.Should().Be(typeof(Guid));
        primitive.BoxedValue.Should().Be(ValidGuid);
        typedPrimitive.Value.Should().Be(ValidGuid);
    }
}
