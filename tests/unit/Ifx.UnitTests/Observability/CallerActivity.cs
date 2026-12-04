using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace vc.Ifx.UnitTests.Observability;

internal sealed class CallerActivity(string name) : Activity(name)
{
    public int Disposals { get; private set; }

    protected override void Dispose(bool disposing) { Disposals++; base.Dispose(disposing); }
}
