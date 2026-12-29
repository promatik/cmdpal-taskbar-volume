using Microsoft.CommandPalette.Extensions.Toolkit;

namespace TaskbarVolumeExtension;

/// <summary>
/// The entry in Command Palette, which shows whether the volume on the taskbar is on.
/// </summary>
internal sealed partial class TaskbarVolumeItem : CommandItem
{
    private static readonly IconInfo OnIcon = new("\uE995");
    private static readonly IconInfo OffIcon = new("\uE992");

    private readonly TaskbarVolume _taskbarVolume;
    private readonly ToggleTaskbarVolumeCommand _command;

    public TaskbarVolumeItem(TaskbarVolume taskbarVolume, ExtensionSettings settings)
        : this(taskbarVolume, new ToggleTaskbarVolumeCommand(taskbarVolume))
    {
        // The page comes with a name in English, whatever the language is.
        var settingsPage = (ContentPage)settings.Settings.SettingsPage;
        settingsPage.Name = Strings.Settings;

        MoreCommands = [new CommandContextItem(settingsPage)];
    }

    private TaskbarVolumeItem(TaskbarVolume taskbarVolume, ToggleTaskbarVolumeCommand command)
        : base(command)
    {
        _taskbarVolume = taskbarVolume;
        _command = command;
        Subtitle = Strings.Subtitle;
        Refresh();

        _taskbarVolume.Changed += Refresh;
    }

    private void Refresh()
    {
        var isOn = _taskbarVolume.IsOn;

        Title = isOn ? Strings.StateOn : Strings.StateOff;
        Icon = isOn ? OnIcon : OffIcon;
        _command.Name = isOn ? Strings.TurnOff : Strings.TurnOn;
    }
}
