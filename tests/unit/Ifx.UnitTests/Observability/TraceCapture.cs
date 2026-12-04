using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace vc.Ifx.UnitTests.Observability;

internal sealed class TraceCapture : IDisposable
{
    private readonly ActivityListener listener;

    public ConcurrentQueue<Activity> Started { get; } = new();
    public ConcurrentQueue<Activity> Stopped { get; } = new();

    public TraceCapture(ActivitySource source, ActivitySamplingResult sampling = ActivitySamplingResult.AllDataAndRecorded)
    {
        listener = new ActivityListener
        {
            ShouldListenTo = candidate => ReferenceEquals(source, candidate),
            Sample = (ref ActivityCreationOptions<ActivityContext> options) => sampling,
            SampleUsingParentId = (ref ActivityCreationOptions<string> options) => sampling,
            ActivityStarted = Started.Enqueue,
            ActivityStopped = Stopped.Enqueue
        };
        ActivitySource.AddActivityListener(listener);
    }

    public void Dispose() => listener.Dispose();
}
