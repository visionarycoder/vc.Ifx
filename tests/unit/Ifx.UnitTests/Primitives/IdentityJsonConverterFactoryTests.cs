using vc.Ifx.Identification;
using System.Text.Json;

namespace vc.Ifx.UnitTests.Primitives;

[TestClass]
public sealed class IdentityJsonConverterFactoryTests
{
    private static readonly Guid ValidGuid = Guid.Parse("12345678-1234-1234-1234-123456789012");

    private readonly JsonSerializerOptions options = new()
    {
        Converters = { new IdentityJsonConverterFactory() }
    };

    [TestMethod]
    public void CanConvert_ShouldAcceptOnlyClosedIdentityTypes()
    {
        var factory = new IdentityJsonConverterFactory();

        factory.CanConvert(typeof(Identity<TestUser>)).Should().BeTrue();
        factory.CanConvert(typeof(Identity<>)).Should().BeFalse();
        factory.CanConvert(typeof(Guid)).Should().BeFalse();
        factory.CanConvert(typeof(string)).Should().BeFalse();
    }

    [TestMethod]
    public void CanConvert_WithNullType_ShouldThrowArgumentNullException()
    {
        var factory = new IdentityJsonConverterFactory();

        Action act = () => factory.CanConvert(null!);

        act.Should().Throw<ArgumentNullException>().WithParameterName("typeToConvert");
    }

    [TestMethod]
    public void CreateConverter_WithInvalidArguments_ShouldThrow()
    {
        var factory = new IdentityJsonConverterFactory();

        Action nullOptions = () => factory.CreateConverter(typeof(Identity<TestUser>), null!);
        Action invalidType = () => factory.CreateConverter(typeof(Guid), options);
        Action nullType = () => factory.CreateConverter(null!, options);

        nullOptions.Should().Throw<ArgumentNullException>().WithParameterName("options");
        invalidType.Should().Throw<ArgumentException>()
            .WithMessage("*closed Identity type is required*")
            .WithParameterName("type");
        nullType.Should().Throw<ArgumentNullException>().WithParameterName("typeToConvert");
    }

    [TestMethod]
    public void Serializer_ShouldRoundTripIdentity()
    {
        var original = Identity<TestUser>.Create(ValidGuid);

        string json = JsonSerializer.Serialize(original, options);
        Identity<TestUser> deserialized = JsonSerializer.Deserialize<Identity<TestUser>>(json, options)!;

        json.Should().Be("\"12345678-1234-1234-1234-123456789012\"");
        deserialized.Should().Be(original);
    }

    [TestMethod]
    public void Serializer_ShouldRejectEmptyIdentityValue()
    {
        Action act = () => JsonSerializer.Deserialize<Identity<TestUser>>("\"00000000-0000-0000-0000-000000000000\"", options);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Identity value cannot be empty*")
            .WithParameterName("value");
    }
}
