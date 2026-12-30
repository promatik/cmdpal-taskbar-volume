using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace TaskbarVolumeExtension;

/// <summary>
/// The options in the settings page of the extension, which stay in a file.
/// </summary>
internal sealed partial class ExtensionSettings : JsonSettingsManager, ICommandSettings
{
    private static readonly int[] VolumeSteps = [2, 4, 6, 8, 10];

    private readonly ToggleSetting _isOn = new("isOn", Strings.IsOnLabel, string.Empty, true);

    // The page shows only the description of a choice, not its label.
    private readonly ChoiceSetSetting _volumeStep = new(
        "volumeStep",
        Strings.VolumeStepLabel,
        Strings.VolumeStepLabel,
        [.. VolumeSteps.Select(step => new ChoiceSetSetting.Choice($"{step}%", step.ToString(CultureInfo.InvariantCulture)))])
    {
        IgnoreUnknownValue = true,
    };

    private readonly ToggleSetting _mutesOnMiddleClick = new("mutesOnMiddleClick", Strings.MuteLabel, Strings.MuteDescription, true);

    public ExtensionSettings()
    {
        var folder = Utilities.BaseSettingsPath("TaskbarVolumeExtension");
        Directory.CreateDirectory(folder);
        FilePath = Path.Combine(folder, "settings.json");

        Settings.Add(_isOn);
        Settings.Add(_volumeStep);
        Settings.Add(_mutesOnMiddleClick);
        LoadSettings();

        Settings.SettingsChanged += (_, _) => SaveSettings();
    }

    public IContentPage SettingsPage => new SettingsPage(Settings);

    public bool IsOn
    {
        get => _isOn.Value;
        set
        {
            _isOn.Value = value;
            SaveSettings();
        }
    }

    /// <summary>
    /// How much each notch of the wheel changes the volume, in percent.
    /// </summary>
    public int VolumeStep => int.Parse(_volumeStep.Value!, CultureInfo.InvariantCulture);

    public bool MutesOnMiddleClick => _mutesOnMiddleClick.Value;
}
