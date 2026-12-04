using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace vc.Ifx.Reflection;
/// <summary>
/// Provides helper methods for reflection operations.
/// </summary>
public static class ReflectionExtensions
{
    private static readonly Module CoreLibraryModule = typeof(object).Module;
    private static readonly string CoreLibraryModuleName = CoreLibraryModule.Name;

    /// <summary>
    /// Gets the name of the calling class.
    /// </summary>
    /// <returns>The name of the calling class. Returns the method name if the class is not found.</returns>
    /// <remarks>Best-effort physical stack inspection; callers' optimized or async frames may be absent.</remarks>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string NameOfCallingClass()
        => NameOfCallingClass(new StackTrace());

    private static string NameOfCallingClass(StackTrace stack)
    {
        string fullName;
        Type? declaringType;
        int skipFrames = 2;
        do
        {
            MethodBase? method = stack.GetFrame(skipFrames)?.GetMethod();
            declaringType = method?.DeclaringType;
            if (declaringType == null)
            {
                return method?.Name ?? "Unknown";
            }
            skipFrames++;
            fullName = declaringType.FullName ?? declaringType.Name;
        }

        while (IsCoreRuntimeModule(declaringType.Module));

        return fullName;
    }

    /// <summary>
    /// Reads the stack frame to get the root calling type.
    /// </summary>
    /// <returns>The type of the calling class, or <c>null</c> if not found.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Type? TypeOfCallingClass()
        => TypeOfCallingClass(new StackTrace());

    private static Type? TypeOfCallingClass(StackTrace stack)
        => stack.GetFrame(2)?.GetMethod()?.ReflectedType;

    private static bool IsCoreRuntimeModule(Module module) =>
        module == CoreLibraryModule
        || string.Equals(module.Name, CoreLibraryModuleName, StringComparison.OrdinalIgnoreCase)
        || string.Equals(module.Name, "mscorlib.dll", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Checks if a type implements a specific interface.
    /// </summary>
    /// <param name="type">The type to check.</param>
    /// <param name="interfaceType">The interface type to check for.</param>
    /// <returns><c>true</c> if the type implements the specified interface; otherwise, <c>false</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="type"/> or <paramref name="interfaceType"/> is null.</exception>
    public static bool ImplementsInterface(this Type type, Type interfaceType)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(interfaceType);
        return interfaceType.IsInterface && interfaceType.IsAssignableFrom(type);
    }

    /// <summary>
    /// Dynamically invokes a method on an object.
    /// </summary>
    /// <param name="obj">The object to invoke the method on.</param>
    /// <param name="methodName">The name of the method to invoke.</param>
    /// <param name="parameters">The parameters to pass to the method.</param>
    /// <returns>The result of the method invocation.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="obj"/> or <paramref name="methodName"/> is null.</exception>
    /// <exception cref="MissingMethodException">Thrown if the method is not found.</exception>
    public static object? InvokeMethod(this object obj, string methodName, params object[] parameters)
    {
        ArgumentNullException.ThrowIfNull(obj);
        ArgumentNullException.ThrowIfNull(methodName);
        MethodInfo? method = obj.GetType().GetMethod(methodName);
        if (method is null)
        {
            throw new MissingMethodException(methodName);
        }
        return method.Invoke(obj, parameters);
    }
}
