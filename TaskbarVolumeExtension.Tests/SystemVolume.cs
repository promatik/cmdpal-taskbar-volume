using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace TaskbarVolumeExtension;

/// <summary>
/// The volume of the speakers in use, asked directly, to see what the commands really did.
/// </summary>
internal sealed partial class SystemVolume
{
    private static readonly Guid EnumeratorClass = new("bcde0395-e52f-467c-8e3d-c4579291692e");

    private readonly IAudioEndpointVolume _endpoint;

    public SystemVolume()
    {
        const uint inProcessServer = 1;
        const int playback = 0, multimedia = 1;

        Marshal.ThrowExceptionForHR(CoCreateInstance(EnumeratorClass, 0, inProcessServer, typeof(IMMDeviceEnumerator).GUID, out var enumerator));
        enumerator.GetDefaultAudioEndpoint(playback, multimedia).Activate(typeof(IAudioEndpointVolume).GUID, inProcessServer, 0, out _endpoint);
    }

    public int Percent
    {
        get => (int)Math.Round(_endpoint.GetMasterVolumeLevelScalar() * 100);
        set => _endpoint.SetMasterVolumeLevelScalar(value / 100f, Guid.Empty);
    }

    public bool IsMuted
    {
        get => _endpoint.GetMute() != 0;
        set => _endpoint.SetMute(value ? 1 : 0, Guid.Empty);
    }

    [LibraryImport("ole32.dll")]
    private static partial int CoCreateInstance(in Guid type, nint outer, uint context, in Guid interfaceId, out IMMDeviceEnumerator enumerator);
}

[GeneratedComInterface]
[Guid("a95664d2-9614-4f35-a746-de8db63617e6")]
internal partial interface IMMDeviceEnumerator
{
    void EnumAudioEndpoints();

    IMMDevice GetDefaultAudioEndpoint(int dataFlow, int role);
}

[GeneratedComInterface]
[Guid("d666063f-1587-4e43-81f1-b948e807363f")]
internal partial interface IMMDevice
{
    void Activate(in Guid interfaceId, uint context, nint parameters, out IAudioEndpointVolume endpoint);
}

[GeneratedComInterface]
[Guid("5cdf2c82-841e-4546-9722-0cf74078229a")]
internal partial interface IAudioEndpointVolume
{
    void RegisterControlChangeNotify();

    void UnregisterControlChangeNotify();

    void GetChannelCount();

    void SetMasterVolumeLevel();

    void SetMasterVolumeLevelScalar(float level, in Guid context);

    void GetMasterVolumeLevel();

    float GetMasterVolumeLevelScalar();

    void SetChannelVolumeLevel();

    void SetChannelVolumeLevelScalar();

    void GetChannelVolumeLevel();

    void GetChannelVolumeLevelScalar();

    void SetMute(int muted, in Guid context);

    int GetMute();
}
