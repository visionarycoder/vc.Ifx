using System.Text.Json;
using vc.Ifx.Temporal;

namespace vc.Ifx.UnitTests.Primitives;

[TestClass]
public sealed class MonthTests
{
    [TestMethod]
    public void EveryOrdinalRoundTripsWithItsCanonicalNameAndAlias()
    {
        Month[] aliases = [Months.Jan, Months.Feb, Months.Mar, Months.Apr, Months.May, Months.Jun,
            Months.Jul, Months.Aug, Months.Sep, Months.Oct, Months.Nov, Months.Dec];
        Assert.AreEqual(12, Months.All.Count);
        for (int i = 0; i < Months.All.Count; i++)
        {
            var month = Months.All[i];
            Assert.AreSame(month, aliases[i]);
            Assert.AreSame(month, Months.FromOrdinal(i + 1));
            Assert.AreEqual(i + 1, month.Ordinal);
            Assert.AreEqual(i, month.Index);
            var restored = JsonSerializer.Deserialize<Month>(JsonSerializer.Serialize(month))!;
            Assert.AreEqual(month.Name, restored.Name);
            Assert.AreEqual(month.Abbreviation, restored.Abbreviation);
            Assert.AreEqual(month.Ordinal, restored.Ordinal);
            var ordinalOnly = JsonSerializer.Deserialize<Month>($$"""{"Ordinal":{{month.Ordinal}}}""")!;
            Assert.AreEqual(month.Name, ordinalOnly.Name);
            Assert.AreEqual(month.Abbreviation, ordinalOnly.Abbreviation);
        }
    }
}
