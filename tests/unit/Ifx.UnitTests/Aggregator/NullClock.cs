using vc.Ifx;
using vc.Ifx.Temporal;

namespace vc.Ifx.UnitTests.Aggregator;

public sealed class NullClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.MinValue;
}
