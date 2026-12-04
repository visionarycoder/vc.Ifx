using System.Text.Json;
using vc.Ifx.Identification;
using vc.Ifx.Querying;
using vc.Ifx.Text;
using vc.Ifx.Finance;
using vc.Ifx.Numerics;

namespace vc.Ifx.UnitTests.Primitives;

[TestClass]
public sealed class ValueSerializationTests
{
    [TestMethod]
    public void ObjectShapeContainsOnlyValueAndPreservesTextSemantics()
    {
        var id = Identity<Marker>.New();
        Assert.AreEqual(7, id.Value.Version);
        Assert.AreEqual(4, Identity<Marker>.NewRandom().Value.Version);
        Assert.AreEqual(id, RoundTrip(id, id.Value.ToString()));
        Assert.AreEqual(" text ", RoundTrip(new NonEmptyText(" text "), " text ").Value);
        Assert.AreEqual("text", RoundTrip(new NonEmptyText<Marker>(" text "), "text").Value);
        Assert.ThrowsExactly<ArgumentException>(() => JsonSerializer.Deserialize<NonEmptyText<Marker>>("""{"Value":" "}"""));
        Assert.ThrowsExactly<ArgumentException>(() => JsonSerializer.Deserialize<Identity<Marker>>("""{"Value":"00000000-0000-0000-0000-000000000000"}"""));
    }

    [TestMethod]
    public void OffsetPageCannotBypassValidationDuringDeserialization()
    {
        var request = new OffsetPageRequest(0, 20);
        Assert.AreEqual(request, JsonSerializer.Deserialize<OffsetPageRequest>(JsonSerializer.Serialize(request)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => JsonSerializer.Deserialize<OffsetPageRequest>("""{"Offset":-1,"Size":20}"""));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new OffsetPageRequest(1, 0));
    }

    [TestMethod]
    public void NumericAndCodeContractsExcludeRuntimeMetadata()
    {
        Assert.AreEqual("ABC", RoundTrip(new Code<Marker>("abc"), "ABC").Value);
        Assert.AreEqual(5, RoundTrip(new PositiveQuantity<Marker>(5), "5").Value);
        Assert.AreEqual(15m, RoundTrip(new Percentage<Marker>(15m), "15").Value);
        Assert.AreEqual(2m, RoundTrip(new NonNegativeAmount<Marker>(2m), "2").Value);
        var id = RoundTrip(new EntityIdentifier<Marker, int>(42), "42");
        id.Deconstruct(out int value);
        Assert.AreEqual(42, value);
        Assert.AreEqual(0, JsonSerializer.Deserialize<EntityIdentifier<Marker, int>>("""{"Value":0}""").Value);
        Assert.ThrowsExactly<ArgumentException>(() => EntityIdentifier<Marker, int>.Create(0));
        Assert.ThrowsExactly<ArgumentException>(() => EntityIdentifier<Marker, string>.Create(" "));
    }

    private static T RoundTrip<T>(T instance, string expected)
    {
        string json = JsonSerializer.Serialize(instance);
        using var document = JsonDocument.Parse(json);
        var property = document.RootElement.EnumerateObject().Single();
        Assert.AreEqual("Value", property.Name);
        Assert.AreEqual(expected, property.Value.ToString());
        return JsonSerializer.Deserialize<T>(json)!;
    }

    private sealed class Marker { }
}
