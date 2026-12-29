using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;

namespace TaskbarVolumeExtension;

/// <summary>
/// Passes the wheel and the middle button to <see cref="TaskbarGestures"/>, wherever the mouse is.
/// </summary>
/// <remarks>
/// Windows holds every mouse event, movements included, until the hook answers. So the hook has a
/// thread of its own, with high priority, and lets the other events through at once.
/// </remarks>
internal sealed unsafe partial class MouseHook : IDisposable
{
    private const uint RenewalInterval = 60_000;

    [ThreadStatic]
    private static TaskbarGestures? _gestures;

    private readonly Thread _thread;
    private uint _threadId;

    /// <exception cref="Win32Exception">Windows refused the hook.</exception>
    public MouseHook(TaskbarGestures gestures)
    {
        using var installed = new ManualResetEventSlim();
        var error = 0;

        _thread = new Thread(() =>
        {
            _gestures = gestures;
            _threadId = NativeMethods.GetCurrentThreadId();

            var hook = Install();
            error = hook == 0 ? Marshal.GetLastPInvokeError() : 0;

            // Also creates the queue of messages, which Dispose needs.
            NativeMethods.SetTimer(0, 0, RenewalInterval, 0);
            installed.Set();

            if (hook != 0)
            {
                Listen(hook);
            }
        })
        {
            Name = "Taskbar mouse",
            IsBackground = true,
            Priority = ThreadPriority.Highest,
        };

        _thread.Start();
        installed.Wait();

        if (error != 0)
        {
            throw new Win32Exception(error);
        }
    }

    public void Dispose()
    {
        NativeMethods.PostThreadMessage(_threadId, NativeMethods.WM_QUIT, 0, 0);
        _thread.Join();
    }

    private static nint Install() =>
        NativeMethods.SetWindowsHookEx(NativeMethods.WH_MOUSE_LL, &OnMouseEvent, NativeLibrary.GetMainProgramHandle(), 0);

    private static void Listen(nint hook)
    {
        while (NativeMethods.GetMessage(out var message, 0, 0, 0) > 0)
        {
            // Windows removes a hook that once answered late, such as when the computer wakes up,
            // and has no way to tell. Renewing it brings it back.
            if (message.Id == NativeMethods.WM_TIMER)
            {
                NativeMethods.UnhookWindowsHookEx(hook);
                hook = Install();
            }
        }

        NativeMethods.UnhookWindowsHookEx(hook);
    }

    [UnmanagedCallersOnly]
    private static nint OnMouseEvent(int code, nint message, MouseEvent* mouse)
    {
        var used = code >= 0 && message switch
        {
            NativeMethods.WM_MOUSEWHEEL => _gestures!.OnWheel(mouse->Point, mouse->WheelDelta),
            NativeMethods.WM_MBUTTONDOWN => _gestures!.OnMiddleButtonDown(mouse->Point),
            NativeMethods.WM_MBUTTONUP => _gestures!.OnMiddleButtonUp(),
            _ => false,
        };

        return used ? 1 : NativeMethods.CallNextHookEx(0, code, message, mouse);
    }
}
