using System.Text.Json;
using vc.Ifx.Filtering;
using vc.Ifx.Querying;

namespace vc.Ifx.UnitTests.Filtering;

[TestClass]
public sealed class FluentFilterSpecTests
{
    private sealed record Row(int Id, string? Name, int? Score);

    private sealed record Request(FilterSpec<Row> Filter);

    private sealed record Contract(DateOnly Due, string[] Tags);

    private sealed record Entity(int Id, DateOnly Due, List<string> Tags);

    private static readonly Row[] Rows = [new(1, null, null), new(2, "Alpha", 10), new(3, "Beta", 20), new(4, "Alpha", 30)];

    [TestMethod]
    public void NestedSpecificationsSurviveTwoComponentBoundaries()
    {
        var names = Filter.For<Row>().StartsWith(x => x.Name, "Al")
            .Or(Filter.For<Row>().EndsWith(x => x.Name, "ta").Build()).Build();
        var filter = Filter.For<Row>().GreaterThanOrEqual(x => x.Score, 10).LessThan(x => x.Id, 4)
            .And(names).Not(new FilterSpec<Row>(x => x.Id == 3)).Build();
        string json = JsonSerializer.Serialize(new Request(filter), JsonSerializerOptions.Web);
        json.Should().NotContain("Predicate").And.NotContain("System.Linq").And.NotContain("Ifx.");
        var received = JsonSerializer.Deserialize<Request>(json, JsonSerializerOptions.Web)!.Filter;
        var next = received.Or(new(x => x.Id == 1)).Not();
        var restored = JsonSerializer.Deserialize<FilterSpec<Row>>(JsonSerializer.Serialize(next))!;
        restored.Apply(Rows).Select(x => x.Id).Should().Equal(3, 4);
        restored.Predicate.ToString().Should().NotContain("Invoke");
        Action readLegacy = () => JsonSerializer.Deserialize<FilterSpec<Row>>("""{"$type":"constant","Value":true}""");
        readLegacy.Should().Throw<JsonException>();
    }

    [TestMethod]
    public void BuilderSnapshotsMembershipAndPreservesLeftToRightGrouping()
    {
        int[] ids = [1, 2];
        var builder = Filter.For<Row>().In(x => x.Id, ids).Or(x => x.Id == 3);
        var before = builder.Build();
        ids[0] = 4;
        var after = builder.GreaterThan(x => x.Id, 1).LessThanOrEqual(x => x.Id, 3)
            .NotEqual(x => x.Name, "Beta").Equal(x => x.Score, 10).Build();
        before.Apply(Rows).Select(x => x.Id).Should().Equal(1, 2, 3);
        after.Apply(Rows).Should().Equal(Rows[1]);
        Filter.For<Row>().Contains(x => x.Name, "ph").Not().Build().Apply(Rows).Should().Equal(Rows[0], Rows[2]);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void CapturedFloatingPointCastsRoundTripWithClrTruncation(bool checkedCast)
    {
        double threshold = 1.9;
        FilterSpec<Row> filter = checkedCast
            ? new(x => x.Id == checked((int)threshold))
            : new(x => x.Id == (int)threshold);
        var restored = JsonSerializer.Deserialize<FilterSpec<Row>>(JsonSerializer.Serialize(filter))!;

        restored.Apply(Rows).Should().Equal(Rows[0]);
    }

    [TestMethod]
    public void CapturedIntegralCastsRespectCheckedAndUncheckedOverflow()
    {
        long value = (long)uint.MaxValue + 2;
        var filter = new FilterSpec<Row>(x => x.Id == unchecked((int)value));
        Action checkedCast = () => new FilterSpec<Row>(x => x.Id == checked((int)value));

        filter.Apply(Rows).Should().Equal(Rows[0]);
        checkedCast.Should().Throw<OverflowException>();
    }

    [TestMethod]
    public void TypedQueryBranchesComposeWithoutChangingTheOriginal()
    {
        var first = Filter.For<Row>().Equal(x => x.Id, 1).Build();
        var last = Filter.For<Row>().Equal(x => x.Id, 4).Build();
        var query = QuerySpec<Row>.For(Rows.AsQueryable()).And(first);
        query.Or(last).Not(first).ToQueryable().Should().Equal(Rows[3]);
        query.ToQueryable().Should().Equal(Rows[0]);
    }

    [TestMethod]
    public void DistinctContractAndEntityTypesSharePathsWithoutSharingClrTypes()
    {
        DateOnly start = new(2026, 12, 1);
        var filter = Filter.For<Contract>().Where(x => x.Due >= start)
            .And(x => x.Tags.Any(tag => tag.StartsWith("A"))).Build();
        string json = JsonSerializer.Serialize(filter);
        var received = JsonSerializer.Deserialize<FilterSpec<Entity>>(json)!;
        Entity[] rows = [new(1, start.AddDays(-1), ["A"]), new(2, start, ["B"]), new(3, start, ["ABC"])];
        QuerySpec<Entity>.For(rows.AsQueryable()).Where(received).ToQueryable().Should().Equal(rows[2]);
        JsonSerializer.Serialize(received).Should().Be(json);
    }

    [TestMethod]
    public void InvalidPredicatesAndWireValuesFailBeforeExecution()
    {
        Action invalid = () => Filter.For<Row>().Equal(x => x.Id + 1, 2);
        invalid.Should().Throw<ArgumentException>();
        foreach (string json in new[]
        {
            "null", "{}", """{"$type":"constant"}""",
            """{"$type":"group","Children":[]}""",
            """{"$type":"condition","Path":"Id","Operator":0,"Value":"bad"}""",
            """{"$type":"condition","Path":"Unknown","Operator":0,"Value":"1"}""",
            """{"$type":"constant","Value":true,"Value":false}""",
            """{"$type":"not","Operand":null}"""
        })
        {
            Action read = () => JsonSerializer.Deserialize<FilterSpec<Row>>(json);
            read.Should().Throw<JsonException>(json);
        }
    }
}
