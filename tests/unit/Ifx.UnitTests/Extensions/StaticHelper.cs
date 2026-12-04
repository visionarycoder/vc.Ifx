using vc.Ifx.Collections;
using vc.Ifx.Conversion;
using vc.Ifx.Numerics;
using vc.Ifx.Reflection;
using vc.Ifx.Temporal;
using vc.Ifx.Configuration;
using System.Runtime.CompilerServices;

namespace vc.Ifx.UnitTests.Extensions;

public static class StaticHelper
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string GetCallingClass()
    {
        return ReflectionExtensions.NameOfCallingClass();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Type? GetCallingType()
    {
        return ReflectionExtensions.TypeOfCallingClass();
    }
}
