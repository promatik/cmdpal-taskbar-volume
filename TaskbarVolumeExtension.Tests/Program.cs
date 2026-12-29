using System;
using System.Linq;
using System.Reflection;

namespace TaskbarVolumeExtension;

internal static class Program
{
    /// <summary>
    /// Runs the tests of the rules or, with "live", tries the real mouse on the real taskbar.
    /// </summary>
    private static int Main(string[] args)
    {
        if (args is ["live"])
        {
            return LiveCheck.Run();
        }

        var tests = typeof(GestureTests).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        var failed = tests.Count(test => !Passes(test));
        Console.WriteLine($"{tests.Length - failed} passed, {failed} failed");

        return failed;
    }

    private static bool Passes(MethodInfo test)
    {
        try
        {
            test.Invoke(null, null);
            return true;
        }
        catch (TargetInvocationException exception)
        {
            Console.WriteLine($"FAILED {test.Name}: {exception.InnerException}");
            return false;
        }
    }
}

internal static class Expect
{
    public static void Equal<T>(T expected, T actual)
    {
        if (!Equals(expected, actual))
        {
            throw new InvalidOperationException($"Expected {expected}, got {actual}.");
        }
    }
}
