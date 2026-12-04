using System.Threading.Channels;

using vc.Ifx;
using vc.Ifx.Pipeline;
using vc.Ifx.Proxy;

namespace vc.Ifx.UnitTests.Pipeline;

internal sealed class MetricsFake : IMetrics
{
    public List<(string Metric, string Label)> Counters { get; } = [];
    public List<(string Metric, string Label, long Value)> Durations { get; } = [];
    public void IncrementCounter(string metric, string label) => Counters.Add((metric, label));
    public void ObserveHistogram(string metric, string label, long value) => Durations.Add((metric, label, value));
}
