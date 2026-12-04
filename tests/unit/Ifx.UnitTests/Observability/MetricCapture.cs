using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace vc.Ifx.UnitTests.Observability;

internal sealed class MetricCapture : IDisposable
{
    private readonly MeterListener listener;

    public ConcurrentQueue<Instrument> Published { get; } = new();
    public ConcurrentQueue<(Instrument Instrument, double Value, KeyValuePair<string, object?>[] Tags)> Samples { get; } = new();

    public MetricCapture(Func<Instrument, bool> include)
    {
        listener = new MeterListener
        {
            InstrumentPublished = (instrument, current) =>
        {
            if (!include(instrument)) return;
            Published.Enqueue(instrument);
            current.EnableMeasurementEvents(instrument);
        }
        };
        listener.SetMeasurementEventCallback<long>((instrument, value, tags, state) => Samples.Enqueue((instrument, value, tags.ToArray())));
        listener.SetMeasurementEventCallback<double>((instrument, value, tags, state) => Samples.Enqueue((instrument, value, tags.ToArray())));
        listener.Start();
    }

    public void Dispose() => listener.Dispose();
}
