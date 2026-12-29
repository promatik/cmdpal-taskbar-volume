using System;
using System.ComponentModel;
using System.Threading;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace TaskbarVolumeExtension;

/// <summary>
/// Changes the volume with the mouse on the taskbar, while it is on and in the way the settings say.
/// </summary>
internal sealed partial class TaskbarVolume : IDisposable
{
    private readonly ExtensionSettings _settings;
    private readonly TaskbarGestures _gestures = new(new WindowsTaskbar(), new WindowsVolume());
    private readonly Lock _lock = new();
    private MouseHook? _hook;

    public TaskbarVolume(ExtensionSettings settings)
    {
        _settings = settings;
        _settings.Settings.SettingsChanged += (_, _) => ApplySettings();
    }

    /// <summary>
    /// Raised when it may have been turned on or off.
    /// </summary>
    public event Action? Changed;

    /// <summary>
    /// Whether it is listening to the mouse. Off, whatever the settings say, if Windows refused it.
    /// </summary>
    public bool IsOn => _hook is not null;

    public void Turn(bool on)
    {
        _settings.IsOn = on;
        ApplySettings();
    }

    public void ApplySettings()
    {
        lock (_lock)
        {
            _gestures.StepsPerNotch = _settings.VolumeStep / WindowsVolume.PercentPerStep;
            _gestures.MutesOnMiddleClick = _settings.MutesOnMiddleClick;

            if (!_settings.IsOn)
            {
                StopListening();
            }
            else if (_hook is null)
            {
                try
                {
                    _hook = new MouseHook(_gestures);
                }
                catch (Win32Exception exception)
                {
                    ExtensionHost.LogMessage(exception.ToString());
                }
            }
        }

        Changed?.Invoke();
    }

    public void Dispose()
    {
        lock (_lock)
        {
            StopListening();
        }
    }

    private void StopListening()
    {
        _hook?.Dispose();
        _hook = null;
    }
}
