using System.Text.Json;
using vc.Ifx.Temporal;

namespace vc.Ifx.UnitTests.Primitives;

[TestClass]
public sealed class MonthTests
{
    [TestMethod]
    public void EveryOrdinalRoundTripsWithItsCanonicalNameAndAlias()
    {
        Month[] months = [Month.January, Month.February, Month.March, Month.April, Month.May, Month.June,
            Month.July, Month.August, Month.September, Month.October, Month.November, Month.December];
        Month[] aliases = [Month.Jan, Month.Feb, Month.Mar, Month.Apr, Month.May, Month.Jun,
            Month.Jul, Month.Aug, Month.Sep, Month.Oct, Month.Nov, Month.Dec];
        for (int i = 0; i < months.Length; i++)
        {
            var month = months[i];
            Assert.AreSame(month, aliases[i]);
            Assert.AreEqual(i + 1, month.Ordinal);
            Assert.AreEqual(i, month.Index);
            var restored = JsonSerializer.Deserialize<Month>(JsonSerializer.Serialize(month))!;
            Assert.AreEqual(month.Name, restored.Name);
            Assert.AreEqual(month.Abbreviation, restored.Abbreviation);
            Assert.AreEqual(month.Ordinal, restored.Ordinal);
        }
    }
}
