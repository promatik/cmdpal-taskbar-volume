using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace TaskbarVolumeExtension;

/// <summary>
/// Turns the volume on the taskbar off when it is on, and on when it is off.
/// </summary>
/// <remarks>
/// A direct command rather than a page, so that a hotkey runs it without opening Command Palette.
/// </remarks>
internal sealed partial class ToggleTaskbarVolumeCommand : InvokableCommand
{
    private readonly TaskbarVolume _taskbarVolume;

    public ToggleTaskbarVolumeCommand(TaskbarVolume taskbarVolume)
    {
        _taskbarVolume = taskbarVolume;

        // Without an id, Command Palette makes one from the title. The title changes with the
        // state, so the user's hotkey and alias would be lost.
        Id = "TaskbarVolume.Toggle";
    }

    public override ICommandResult Invoke()
    {
        var turnOn = !_taskbarVolume.IsOn;
        _taskbarVolume.Turn(turnOn);

        if (_taskbarVolume.IsOn != turnOn)
        {
            return CommandResult.ShowToast(Strings.Failed);
        }

        return CommandResult.ShowToast(turnOn ? Strings.TurnedOn : Strings.TurnedOff);
    }
}
