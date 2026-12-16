using System.Text.Json;
using vc.Ifx.Filtering;
using vc.Ifx.Querying;

namespace vc.Ifx.UnitTests.Filtering;

[TestClass]
public sealed class FilterSpecBoundaryTests
{
    [TestMethod]
    public void FilterNode_JsonRoundTrip_PreservesQueryMeaning()
    {
        FilterNode node = new FilterGroup(FilterCombination.And,
        [
            new FilterCondition(nameof(Row.Id), FilterOperation.GreaterOrEqual, "2"),
            new FilterNegation(new FilterCondition(nameof(Row.Name), FilterOperation.Equals, "skip"))
        ]);
        string json = JsonSerializer.Serialize(FilterSpec<Row>.FromFilterNode(node));
        FilterNode restored = JsonSerializer.Deserialize<FilterSpec<Row>>(json)!.ToFilterNode();
        Row[] rows = [new(1, "one"), new(2, "two"), new(3, "skip")];

        Row[] result = QuerySpec<Row>.For(rows.AsQueryable()).ApplyFilter(restored).ToQueryable().ToArray();

        result.Should().Equal(rows[1]);
        json.Should().NotContain("System.Linq.Expressions");
    }

    [TestMethod]
    public void CursorPage_ResumeToken_ReturnsFollowingRows()
    {
        Row[] rows = [new(3, "three"), new(1, "one"), new(2, "two")];
        CursorPage<Row> first = QuerySpec<Row>.For(rows.AsQueryable()).UseKey(row => row.Id).ToCursorPage(2);

        CursorPage<Row> second = QuerySpec<Row>.For(rows.AsQueryable()).UseKey(row => row.Id)
            .AfterCursor(first.NextCursor!).ToCursorPage(2);

        first.Items.Select(row => row.Id).Should().Equal(1, 2);
        second.Items.Select(row => row.Id).Should().Equal(3);
        second.NextCursor.Should().BeNull();
    }

    [TestMethod]
    public void CursorPage_InvalidToken_RejectsMalformedInput()
    {
        Row[] rows = [new(1, "one")];
        Action invalid = () => QuerySpec<Row>.For(rows.AsQueryable()).UseKey(row => row.Id)
            .AfterCursor("invalid token").ToCursorPage(2);

        invalid.Should().Throw<FormatException>();
    }

    [TestMethod]
    public void IfxAssembly_References_AllowOnlyArchiveProjectionsAndExcludeCompilerTools()
    {
        string[] references = typeof(FilterNode).Assembly.GetReferencedAssemblies().Select(item => item.Name!).ToArray();

        references.Should().Contain("Azure.Messaging.ServiceBus");
        references.Should().Contain("Microsoft.EntityFrameworkCore");
        references.Should().NotContain(name => name.StartsWith("Microsoft.CodeAnalysis", StringComparison.Ordinal));
        references.Where(name => name.StartsWith("Ifx.", StringComparison.Ordinal))
            .Should().BeEquivalentTo("Ifx.Archiving", "Ifx.Archiving.SevenZip");
    }

    private sealed record Row(int Id, string Name);

    [TestMethod]
    public void IfxCrossPlatformTarget_References_ExcludeSeparateProviderAssembliesAndWindowsMessaging()
    {
        string[] references = typeof(vc.Ifx.Querying.EntityFrameworkCore.Filtering.EfFilterExecutionStrategy).Assembly
            .GetReferencedAssemblies().Select(item => item.Name!).ToArray();

        references.Should().NotContain(name => name == "Ifx.Integrations"
            || name == "Ifx.Integrations.Azure"
            || name == "Ifx.Integrations.Windows"
            || name == "Experimental.System.Messaging");
    }
}
