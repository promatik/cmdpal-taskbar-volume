using System.ComponentModel;
using System.Runtime.InteropServices;

namespace TaskbarVolumeExtension;

/// <summary>
/// Moves the real mouse and uses its buttons.
/// </summary>
internal static unsafe partial class Pointer
{
    private const uint Move = 0x0001;
    private const uint MiddleDown = 0x0020;
    private const uint MiddleUp = 0x0040;
    private const uint WheelTurn = 0x0800;

    public static ScreenPoint Position
    {
        get
        {
            GetCursorPos(out var point);
            return point;
        }

        set => SetCursorPos(value.X, value.Y);
    }

    public static void Nudge(int x) => Send(new MouseInput { X = x, Flags = Move });

    public static void Wheel(int delta) => Send(new MouseInput { Data = delta, Flags = WheelTurn });

    public static void MiddleClick()
    {
        Send(new MouseInput { Flags = MiddleDown });
        Send(new MouseInput { Flags = MiddleUp });
    }

    private static void Send(MouseInput input)
    {
        if (SendInput(1, &input, sizeof(MouseInput)) == 0)
        {
            throw new Win32Exception();
        }
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCursorPos(out ScreenPoint point);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetCursorPos(int x, int y);

    [LibraryImport("user32.dll", SetLastError = true)]
    private static partial uint SendInput(uint count, MouseInput* inputs, int size);

    /// <summary>
    /// An INPUT with the type 0, which is the mouse.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct MouseInput
    {
        private readonly nint _type;
        public int X;
        public int Y;
        public int Data;
        public uint Flags;
        private readonly uint _time;
        private readonly nuint _extraInfo;
    }
}
