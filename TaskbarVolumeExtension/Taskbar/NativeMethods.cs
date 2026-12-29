using System.Runtime.InteropServices;

namespace TaskbarVolumeExtension;

/// <summary>
/// A point on the screen, in pixels. The left of a second screen can be negative.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal readonly record struct ScreenPoint(int X, int Y);

/// <summary>
/// What Windows tells a mouse hook about an event (MSLLHOOKSTRUCT).
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal readonly struct MouseEvent
{
    public readonly ScreenPoint Point;
    private readonly uint _data;
    private readonly uint _flags;
    private readonly uint _time;
    private readonly nuint _extraInfo;

    /// <summary>
    /// How far the wheel turned: 120 for each notch, and negative towards the user.
    /// </summary>
    public int WheelDelta => (short)(_data >> 16);
}

/// <summary>
/// A message in the queue of a thread (MSG).
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal readonly struct ThreadMessage
{
    private readonly nint _window;
    public readonly uint Id;
    private readonly nuint _wParam;
    private readonly nint _lParam;
    private readonly uint _time;
    private readonly ScreenPoint _point;
}

internal static unsafe partial class NativeMethods
{
    public const int WH_MOUSE_LL = 14;

    public const int WM_QUIT = 0x0012;
    public const int WM_TIMER = 0x0113;
    public const int WM_MBUTTONDOWN = 0x0207;
    public const int WM_MBUTTONUP = 0x0208;
    public const int WM_MOUSEWHEEL = 0x020A;
    public const int WM_APPCOMMAND = 0x0319;

    public const uint GA_ROOT = 2;

    [LibraryImport("user32.dll", EntryPoint = "SetWindowsHookExW", SetLastError = true)]
    public static partial nint SetWindowsHookEx(int type, delegate* unmanaged<int, nint, MouseEvent*, nint> procedure, nint module, uint threadId);

    [LibraryImport("user32.dll")]
    public static partial nint CallNextHookEx(nint hook, int code, nint message, MouseEvent* mouse);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool UnhookWindowsHookEx(nint hook);

    [LibraryImport("user32.dll", EntryPoint = "GetMessageW")]
    public static partial int GetMessage(out ThreadMessage message, nint window, uint first, uint last);

    [LibraryImport("user32.dll")]
    public static partial nuint SetTimer(nint window, nuint id, uint milliseconds, nint procedure);

    [LibraryImport("kernel32.dll")]
    public static partial uint GetCurrentThreadId();

    [LibraryImport("user32.dll", EntryPoint = "PostThreadMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool PostThreadMessage(uint threadId, uint message, nuint wParam, nint lParam);

    [LibraryImport("user32.dll", EntryPoint = "PostMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool PostMessage(nint window, uint message, nint wParam, nint lParam);

    [LibraryImport("user32.dll", EntryPoint = "FindWindowW", StringMarshalling = StringMarshalling.Utf16)]
    public static partial nint FindWindow(string className, string? title);

    [LibraryImport("user32.dll")]
    public static partial nint WindowFromPoint(ScreenPoint point);

    [LibraryImport("user32.dll")]
    public static partial nint GetAncestor(nint window, uint flags);

    [LibraryImport("user32.dll", EntryPoint = "GetClassNameW")]
    public static partial int GetClassName(nint window, char* name, int length);
}
