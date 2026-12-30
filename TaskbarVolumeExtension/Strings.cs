using System.Globalization;
using System.Resources;

namespace TaskbarVolumeExtension;

/// <summary>
/// The texts in Properties/Strings.resx (English) and Properties/Strings.pt.resx (Portuguese).
/// </summary>
internal static class Strings
{
    private static readonly ResourceManager Resources = new("TaskbarVolumeExtension.Properties.Strings", typeof(Strings).Assembly);

    public static string StateOn => Get(nameof(StateOn));

    public static string StateOff => Get(nameof(StateOff));

    public static string Subtitle => Get(nameof(Subtitle));

    public static string TurnOn => Get(nameof(TurnOn));

    public static string TurnOff => Get(nameof(TurnOff));

    public static string TurnedOn => Get(nameof(TurnedOn));

    public static string TurnedOff => Get(nameof(TurnedOff));

    public static string Settings => Get(nameof(Settings));

    public static string Save => Get(nameof(Save));

    public static string IsOnLabel => Get(nameof(IsOnLabel));

    public static string VolumeStepLabel => Get(nameof(VolumeStepLabel));

    public static string MuteLabel => Get(nameof(MuteLabel));

    public static string MuteDescription => Get(nameof(MuteDescription));

    public static string Failed => Get(nameof(Failed));

    private static string Get(string name) => Resources.GetString(name, CultureInfo.CurrentUICulture) ?? name;
}
