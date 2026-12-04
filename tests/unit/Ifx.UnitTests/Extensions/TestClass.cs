using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using Moq;
using vc.Ifx.Collections;
using vc.Ifx.Conversion;
using vc.Ifx.Numerics;
using vc.Ifx.Reflection;
using vc.Ifx.Temporal;
using vc.Ifx.Configuration;

namespace vc.Ifx.UnitTests.Extensions;

public class TestClass : IDisposable
{
    public string GetValue() => "TestValue";

    public void ThrowException() => throw new InvalidOperationException("Expected fixture failure.");

    public void OverloadedMethod() { }

    public void OverloadedMethod(int value) { }

    public void Dispose() { }
}
