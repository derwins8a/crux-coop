using System.Runtime.Versioning;
using Nucleus.Abstractions.Interfaces;
using Nucleus.Abstractions.Models;
using Nucleus.Core.Models;
using Nucleus.Infrastructure.Windows.Interop;

namespace Nucleus.Infrastructure.Windows;

[SupportedOSPlatform("windows")]
public class XInputProvider : IHardwareProvider
{
    public InputType ProvidedType => InputType.XInput;
    
    private readonly IHidManager _hidManager;

    // The DI container will provide the WindowsHidManager here!
    public XInputProvider(IHidManager hidManager)
    {
        _hidManager = hidManager;
    }
    public IEnumerable<IDeviceInfo> DiscoverDevices()
    {
        var devices = new List<IDeviceInfo>();

        // OpenXinput supports up to 16 controllers
        for (uint i = 0; i < 16; i++)
        {
            if (XInputNative.XInputGetState(i, out _) == 0) // 0 means Success (ERROR_SUCCESS)
            {
                // NEW: Correlate this index with a real System HID ID
                // This replaces the placeholder "XINPUT_CONTROLLER_i"
                string realHid = _hidManager.GetXInputHidId(i); 

                devices.Add(new DeviceInfo
                {
                    Name = $"Xbox Controller {i + 1}",
                    HidId = realHid, 
                    Type = InputType.XInput,
                    Index = (int)i
                });
            }
        }

        return devices;
    }
    
    public GamepadState GetState(int internalIndex)
    {
        var state = new GamepadState();
        
        // Call the Interop method we wrote earlier
        if (XInputNative.XInputGetState((uint)internalIndex, out var nativeState) == 0)
        {
            state.IsConnected = true;
            // Map the bitmask buttons to our simple model
            // 0x1000 = A, 0x2000 = B, etc. (Standard XInput constants)
            state.Buttons_A = (nativeState.Gamepad.Buttons & 0x1000) != 0;
            state.Buttons_B = (nativeState.Gamepad.Buttons & 0x2000) != 0;
            state.LeftStickX = nativeState.Gamepad.LeftThumbX;
            state.LeftStickY = nativeState.Gamepad.LeftThumbY;
        }

        return state;
    }
}