using System;
using System.Threading;

namespace TaskbarVolumeExtension;

/// <summary>
/// The taskbar of Windows 11, on every screen.
/// </summary>
internal sealed unsafe class WindowsTaskbar : ITaskbar
{
    private const int LongestName = 32;

    private readonly Lazy<IUIAutomation> _automation = new(UIAutomation.Create, LazyThreadSafetyMode.PublicationOnly);

    public bool Contains(ScreenPoint point)
    {
        var window = NativeMethods.GetAncestor(NativeMethods.WindowFromPoint(point), NativeMethods.GA_ROOT);
        var name = stackalloc char[LongestName];
        var length = NativeMethods.GetClassName(window, name, LongestName);

        return new ReadOnlySpan<char>(name, length) is "Shell_TrayWnd" or "Shell_SecondaryTrayWnd";
    }

    public bool IsFreeOrVolume(ScreenPoint point)
    {
        if (_automation.Value.ElementFromPoint(point, out var element) < 0 || element is null)
        {
            return false;
        }

        return element.GetText(UIAutomation.AutomationIdProperty) switch
        {
            "TaskbarFrame" => true,
            "SystemTrayIcon" => HasVolumeIcon(element),
            _ => false,
        };
    }

    // The name of the button is translated, but its icon is always a character of the icon font of
    // Windows: muted, or with none to three waves.
    private bool HasVolumeIcon(IUIAutomationElement button)
    {
        var walker = _automation.Value.GetRawViewWalker();
        walker.GetFirstChildElement(button, out var part);

        while (part is not null)
        {
            if (part.GetText(UIAutomation.NameProperty) is "\uE74F" or "\uE992" or "\uE993" or "\uE994" or "\uE995")
            {
                return true;
            }

            walker.GetNextSiblingElement(part, out part);
        }

        return false;
    }
}
