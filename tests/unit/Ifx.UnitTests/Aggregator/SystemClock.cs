using vc.Ifx;
using vc.Ifx.Time;

namespace vc.Ifx.UnitTests.Aggregator;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
