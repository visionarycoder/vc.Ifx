using vc.Ifx;
using vc.Ifx.Time;

namespace vc.Ifx.UnitTests.Aggregator;

public sealed class NullClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.MinValue;
}
