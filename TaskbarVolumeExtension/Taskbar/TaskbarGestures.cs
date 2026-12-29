using System;
using System.Threading.Tasks;

namespace TaskbarVolumeExtension;

internal interface ITaskbar
{
    /// <summary>
    /// Whether the point is on the taskbar of any screen.
    /// </summary>
    bool Contains(ScreenPoint point);

    /// <summary>
    /// Whether the point of the taskbar is empty or has the volume icon. Anything else, such as an
    /// app, has a middle click of its own.
    /// </summary>
    bool IsFreeOrVolume(ScreenPoint point);
}

internal interface IVolume
{
    /// <summary>
    /// Turns the volume up, or down when negative, by this many steps of Windows.
    /// </summary>
    void Change(int steps);

    void ToggleMute();
}

/// <summary>
/// What the mouse does on the taskbar: the wheel changes the volume, and the middle button turns
/// the sound off and on.
/// </summary>
/// <remarks>
/// Each method answers whether it used the event. If so, Windows and the other apps don't get it.
/// </remarks>
internal sealed class TaskbarGestures(ITaskbar taskbar, IVolume volume)
{
    private const int Notch = 120;

    // Explorer usually answers in 2 ms. The mouse stands still for as long as this takes.
    private static readonly TimeSpan LongestWait = TimeSpan.FromMilliseconds(50);

    private int _partOfNotch;
    private bool _usedMiddleButton;

    /// <summary>
    /// How many steps of Windows the volume changes with each notch of the wheel.
    /// </summary>
    public int StepsPerNotch { get; set; } = 1;

    public bool MutesOnMiddleClick { get; set; } = true;

    public bool OnWheel(ScreenPoint point, int delta)
    {
        if (!taskbar.Contains(point))
        {
            return false;
        }

        // Touchpads and smooth wheels send a notch in parts. Turning the other way starts over.
        var turnedBack = Math.Sign(delta) != Math.Sign(_partOfNotch);
        _partOfNotch = turnedBack ? delta : _partOfNotch + delta;

        volume.Change(_partOfNotch / Notch * StepsPerNotch);
        _partOfNotch %= Notch;

        return true;
    }

    public bool OnMiddleButtonDown(ScreenPoint point)
    {
        _usedMiddleButton = MutesOnMiddleClick && taskbar.Contains(point) && ToggleMuteAt(point);

        return _usedMiddleButton;
    }

    public bool OnMiddleButtonUp()
    {
        var used = _usedMiddleButton;
        _usedMiddleButton = false;

        return used;
    }

    private bool ToggleMuteAt(ScreenPoint point)
    {
        var toggled = Task.Run(() =>
        {
            if (!taskbar.IsFreeOrVolume(point))
            {
                return false;
            }

            volume.ToggleMute();
            return true;
        });

        // When Explorer takes too long, the click goes through and the sound changes a bit later.
        return Task.WaitAny([toggled], LongestWait) == 0 && toggled.IsCompletedSuccessfully && toggled.Result;
    }
}
