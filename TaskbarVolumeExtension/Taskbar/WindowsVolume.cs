using System;

namespace TaskbarVolumeExtension;

/// <summary>
/// The volume of Windows, changed as the volume keys of a keyboard do, so that the Windows
/// indicator appears.
/// </summary>
/// <remarks>
/// The commands are left for the taskbar to handle, without waiting for it. Pressing the keys
/// themselves would not work while an app that runs as administrator is in use.
/// </remarks>
internal sealed class WindowsVolume : IVolume
{
    /// <summary>
    /// How much Windows changes the volume with each command.
    /// </summary>
    public const int PercentPerStep = 2;

    private const int MuteCommand = 8;
    private const int DownCommand = 9;
    private const int UpCommand = 10;

    public void Change(int steps) => Send(steps > 0 ? UpCommand : DownCommand, Math.Abs(steps));

    public void ToggleMute() => Send(MuteCommand, 1);

    private static void Send(int command, int times)
    {
        var taskbar = NativeMethods.FindWindow("Shell_TrayWnd", null);

        for (var i = 0; i < times; i++)
        {
            NativeMethods.PostMessage(taskbar, NativeMethods.WM_APPCOMMAND, taskbar, command << 16);
        }
    }
}
