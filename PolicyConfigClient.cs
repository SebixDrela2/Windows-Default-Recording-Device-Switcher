using System.Runtime.InteropServices;

namespace AudioSwitcher;

internal enum ERole : uint
{
    eConsole = 0,
    eMultimedia = 1,
    eCommunications = 2
}

[ComImport]
[Guid("870AF99C-171D-4F9E-AF0D-E63DF40C2BC9")]
internal class PolicyConfigClientComInterop { }

[Guid("F8679F50-850A-41CF-9C72-430F290290C8")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IPolicyConfig
{
    [PreserveSig] int GetMixFormat();
    [PreserveSig] int GetDeviceFormat();
    [PreserveSig] int ResetDeviceFormat();
    [PreserveSig] int SetDeviceFormat();
    [PreserveSig] int GetProcessingPeriod();
    [PreserveSig] int SetProcessingPeriod();
    [PreserveSig] int GetShareMode();
    [PreserveSig] int SetShareMode();
    [PreserveSig] int GetPropertyValue();
    [PreserveSig] int SetPropertyValue();

    [PreserveSig]
    int SetDefaultEndpoint(
        [In, MarshalAs(UnmanagedType.LPWStr)] string wszDeviceId,
        [In, MarshalAs(UnmanagedType.U4)] ERole role);

    [PreserveSig] int SetEndpointVisibility();
}

internal sealed class PolicyConfigClient
{
    private readonly IPolicyConfig _policyConfig;

    public PolicyConfigClient()
    {
        _policyConfig = (IPolicyConfig)new PolicyConfigClientComInterop();
    }

    public void SetDefaultEndpoint(string deviceId, ERole role)
    {
        var hr = _policyConfig.SetDefaultEndpoint(deviceId, role);

        Marshal.ThrowExceptionForHR(hr);
    }
}