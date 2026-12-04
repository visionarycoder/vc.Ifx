using System.Threading.Channels;

using vc.Ifx;
using vc.Ifx.Pipeline;
using vc.Ifx.Proxy;

namespace vc.Ifx.UnitTests.Pipeline;

internal sealed class ManualClock : TimeProvider
{
    private readonly Channel<(Timer Timer, TimeSpan Delay)> timers = Channel.CreateUnbounded<(Timer, TimeSpan)>();
    public long Ticks { get; set; }
    public override long TimestampFrequency => 1000;
    public override long GetTimestamp() => Ticks;
    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var timer = new Timer(this, callback, state);
        timer.Change(dueTime, period);
        return timer;
    }
    public async Task<TimeSpan> FireNextAsync()
    {
        var scheduled = await timers.Reader.ReadAsync();
        scheduled.Timer.Fire();
        return scheduled.Delay;
    }
    private sealed class Timer(ManualClock clock, TimerCallback callback, object? state) : ITimer
    {
        private bool disposed;
        public bool Change(TimeSpan dueTime, TimeSpan period)
        {
            if (dueTime != global::System.Threading.Timeout.InfiniteTimeSpan)
                clock.timers.Writer.TryWrite((this, dueTime));
            return true;
        }
        public void Fire() { if (!disposed) callback(state); }
        public void Dispose() => disposed = true;
        public ValueTask DisposeAsync() { Dispose(); return ValueTask.CompletedTask; }
    }
}
