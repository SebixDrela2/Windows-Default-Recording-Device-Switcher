using NAudio.CoreAudioApi;

namespace AudioSwitcher;

internal sealed class AudioDeviceSwitcher : IDisposable
{
    private readonly MMDeviceEnumerator _enumerator = new();
    private readonly PolicyConfigClient _policyConfig = new();

    public MMDevice[] GetActiveRecordingDevices()
    {
        var collection = _enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active);
        var devices = new MMDevice[collection.Count];

        for (var i = 0; i < collection.Count; i++)
        {
            devices[i] = collection[i];
        }

        return devices;
    }

    public MMDevice GetDefaultRecordingDevice() => _enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Multimedia);

    public MMDevice ToggleDefaultRecordingDevice()
    {
        var devices = GetActiveRecordingDevices();

        if (devices.Length is 0)
        {
            throw new InvalidOperationException("No active recording devices were found.");
        }

        if (devices.Length is 1)
        {
            return devices.First();
        }

        var current = GetDefaultRecordingDevice();

        var currentIndex = Array.FindIndex(devices, d => string.Equals(d.ID, current.ID, StringComparison.OrdinalIgnoreCase));
        var nextIndex = (currentIndex + 1) % devices.Length;
        var next = devices[nextIndex];

        SetDefaultRecordingDevice(next);

        return next;
    }

    public void SetDefaultRecordingDevice(MMDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);

        _policyConfig.SetDefaultEndpoint(device.ID, ERole.eConsole);
        _policyConfig.SetDefaultEndpoint(device.ID, ERole.eMultimedia);
        _policyConfig.SetDefaultEndpoint(device.ID, ERole.eCommunications);
    }

    public void Dispose() => _enumerator.Dispose();
}