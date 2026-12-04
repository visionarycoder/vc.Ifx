using System.Text.Json;
using vc.Ifx.Filtering;
using vc.Ifx.Querying;

namespace vc.Ifx.UnitTests.Filtering;

[TestClass]
public sealed class PortableSpecificationTests
{
    private sealed record Row(int Id, int Limit, string? Name, bool Active, int[] Scores);

    private static readonly Row[] Rows = [new(1, 2, null, false, []), new(2, 4, "Blue", true, [1, 2]), new(3, 2, " ", true, [3])];

    private static FilterSpec<Row> RoundTrip(FilterSpec<Row> filter) =>
        JsonSerializer.Deserialize<FilterSpec<Row>>(JsonSerializer.Serialize(filter))!;

    [TestMethod]
    public void CapturesAreFrozenBeforeFirstReadAndWireValuesAreTyped()
    {
        int min = 2;
        int[] ids = [1, 2];
        var filter = new FilterSpec<Row>(x => x.Active && x.Id >= min && ids.Contains(x.Id));
        min = 3;
        ids[1] = 3;
        string json = JsonSerializer.Serialize(filter);
        json.Should().Contain("\"version\":1").And.Contain("\"value\":true").And.Contain("\"values\":[1,2]").And.Contain("\"GreaterThanOrEqual\"");
        filter.Apply(Rows).Should().Equal(Rows[1]);
        RoundTrip(filter).Apply(Rows).Should().Equal(Rows[1]);
        filter.Predicate.Should().BeSameAs(filter.Predicate);
    }

    [TestMethod]
    public void GroupsCollectionsAndMemberComparisonsRoundTrip()
    {
        var filter = FilterSpec<Row>.Create().IsNotEmpty(x => x.Name).WhereIf(false, x => false)
            .And(g => g.Between(x => x.Id, 1, 3, false, false).Or(x => x.Id > x.Limit))
            .HasElements(x => x.Scores).Any(x => x.Scores, s => s >= 2)
            .All(x => x.Scores, s => s > 0).None(x => x.Scores, s => s > 3)
            .AndNot(g => g.IsNullOrWhiteSpace(x => x.Name)).NotIn(x => x.Id, [1, 4]).Build();
        RoundTrip(filter).Apply(Rows).Should().Equal(Rows[1]);
        var pair = FilterSpec<Row>.Create().CompareMembers(x => x.Id, FilterOperation.GreaterThan, x => x.Limit).Build();
        RoundTrip(pair).Apply(Rows).Should().Equal(Rows[2]);
        var date = FilterSpec<DateTime>.Create().OnDate(x => x, new(2026, 12, 3)).Build();
        DateTime start = new(2026, 12, 3);
        date.Apply(new[] { start.AddTicks(-1), start, start.AddDays(1).AddTicks(-1), start.AddDays(1) }).Should().HaveCount(2);
    }

    [TestMethod]
    public void PolicyValidatesBothOperandsAndCollectionScopes()
    {
        var policy = FilterPolicy<Row>.Create().Allow(x => x.Id, FilterOperation.In, FilterOperation.GreaterThan)
            .Allow(x => x.Scores, FilterOperation.Any).Allow("Scores.$", FilterOperation.Equals)
            .MaxConditions(2).MaxDepth(2).MaxMembershipValues(2).MaxPageSize(20).Build();
        var filter = FilterSpec<Row>.Create().In(x => x.Id, [1, 2]).Build();
        policy.Validate(filter, 20).Success.Should().BeTrue();
        var limited = QuerySpec<Row>.For(Rows.AsQueryable()).Where(filter, policy).OrderBy(x => x.Id);
        Action large = () => limited.Page(0, 21).ToQueryable();
        large.Should().Throw<ArgumentOutOfRangeException>();
        Action cursor = () => limited.UseKey(x => x.Id).ToCursorPage(21);
        cursor.Should().Throw<ArgumentOutOfRangeException>();
        policy.Validate(filter, 21).ErrorsCollection.Should().ContainSingle();
        policy.Validate(new(x => x.Id > x.Limit)).Success.Should().BeFalse();
        policy.Validate(new(x => x.Scores.Any(v => v == 1))).Success.Should().BeTrue();
        policy.Validate(new(x => x.Scores.Any(v => v > 1))).Success.Should().BeFalse();
        policy.Validate(filter.Not().Not()).Success.Should().BeFalse();
        policy.Validate(FilterSpec<Row>.Create().In(x => x.Id, [1, 2, 3]).Build()).Success.Should().BeFalse();
        policy.Validate(new(x => x.Id > 1 && x.Id > 2 && x.Id > 3)).Success.Should().BeFalse();
        Action apply = () => QuerySpec<Row>.For(Rows.AsQueryable()).Where(new FilterSpec<Row>(x => x.Active), policy);
        apply.Should().Throw<ArgumentException>();
    }

    [TestMethod]
    public void WireRejectsAmbiguousOrMalformedRequests()
    {
        foreach (var json in new[]
        {
            """{"version":2,"operator":"Constant","value":true}""",
            """{"version":1,"operator":"And","conditions":[]}""",
            """{"version":1,"operator":"Equal","property":"Id","value":"1"}""",
            """{"version":1,"operator":"Equal","property":"Id","value":1,"value":2}""",
            """{"version":1,"operator":"Equal","property":"Id","value":1,"extra":true}""",
            """{"version":1,"operator":"In","property":"Id","values":[1,null]}""",
            """{"version":1,"operator":"0","property":"Id","value":1}"""
        })
        {
            Action read = () => JsonSerializer.Deserialize<FilterSpec<Row>>(json);
            read.Should().Throw<JsonException>(json);
        }
    }
}
