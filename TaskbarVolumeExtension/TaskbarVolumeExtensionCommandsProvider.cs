using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace TaskbarVolumeExtension;

public sealed partial class TaskbarVolumeExtensionCommandsProvider : CommandProvider
{
    private readonly TaskbarVolume _taskbarVolume;
    private readonly ICommandItem[] _commands;

    public TaskbarVolumeExtensionCommandsProvider()
    {
        var settings = new ExtensionSettings();
        _taskbarVolume = new TaskbarVolume(settings);
        _commands = [new TaskbarVolumeItem(_taskbarVolume, settings)];

        Id = "TaskbarVolume";
        DisplayName = "Taskbar Volume";
        Icon = IconHelpers.FromRelativePath("Assets\\Icon.png");
        Settings = settings.Settings;

        // The extension listens to the mouse, so Command Palette must keep it running instead of
        // caching its commands.
        Frozen = false;
    }

    /// <summary>
    /// Command Palette calls this when it starts the extension.
    /// </summary>
    public override void InitializeWithHost(IExtensionHost host)
    {
        base.InitializeWithHost(host);
        _taskbarVolume.ApplySettings();
    }

    public override ICommandItem[] TopLevelCommands() => _commands;

    public override void Dispose()
    {
        _taskbarVolume.Dispose();
        base.Dispose();
    }
}
