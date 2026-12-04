using vc.Ifx.Extensions;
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
