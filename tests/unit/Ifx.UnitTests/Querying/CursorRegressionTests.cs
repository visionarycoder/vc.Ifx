using System.Globalization;
using vc.Ifx.Querying;

namespace vc.Ifx.UnitTests.Querying;

[TestClass]
public sealed class CursorRegressionTests
{
    private sealed record Row(int Id, string Name, TimeOnly Time);

    private static readonly Row[] Rows = [new(1, "A", new(123456789L)), new(2, "B", new(123456790L))];

    private static QuerySpec<Row> Query => QuerySpec<Row>.For(Rows.AsQueryable()).UseKey(x => x.Id);

    [TestMethod]
    public void EmptyGroupsCannotBroadenAQuery()
    {
        Action empty = () => Query.Where(x => false).Or(g => g);
        empty.Should().Throw<InvalidOperationException>();
    }

    [TestMethod]
    public void AllExecutionPathsHonorSeekAndRejectChangedOrdering()
    {
        var query = Query.OrderBy(x => x.Name);
        string token = query.ToCursorPage(1).NextCursor!;
        var next = query.AfterCursor(token);
        next.ToQueryable().Should().Equal(Rows[1]);
        next.Apply(Rows.AsQueryable()).Should().Equal(Rows[1]);
        next.ToCursorPage(1).Items.Should().Equal(Rows[1]);
        Action changed = () => Query.OrderByDescending(x => x.Name).AfterCursor(token).ToQueryable();
        changed.Should().Throw<FormatException>();
        Action offset = () => next.SkipItems(1).ToQueryable();
        offset.Should().Throw<InvalidOperationException>();
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void CursorUsesTheSameStringEquivalenceAsOrdering(bool descending)
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            Row[] rows = [new(1, "Caf\u00e9", default), new(2, "Cafe\u0301", default)];
            var query = QuerySpec<Row>.For(rows.AsQueryable()).UseKey(x => x.Id);
            query = descending ? query.OrderByDescending(x => x.Name) : query.OrderBy(x => x.Name);

            var first = query.ToCursorPage(1);
            var second = query.AfterCursor(first.NextCursor).ToCursorPage(1);

            first.Items.Should().Equal(rows[0]);
            first.NextCursor.Should().NotBeNull();
            second.Items.Should().Equal(rows[1]);
            second.NextCursor.Should().BeNull();
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [TestMethod]
    public void SubsecondKeysRoundTripExactly()
    {
        var query = Query.OrderBy(x => x.Time);
        query.AfterCursor(query.BuildCursor(Rows[0])).ToCursorPage(1).Items.Should().Equal(Rows[1]);
    }
}
