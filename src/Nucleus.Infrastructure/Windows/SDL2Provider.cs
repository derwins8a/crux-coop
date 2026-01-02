using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Nucleus.Abstractions.Interfaces;
using Nucleus.Abstractions.Models;
using Nucleus.Core.Models;
using Nucleus.Infrastructure.Windows.Interop;

namespace Nucleus.Infrastructure.Windows;

[SupportedOSPlatform("windows")]
public class SDL2Provider : IHardwareProvider
{
    public InputType ProvidedType => InputType.SDL2;
    
    private readonly IHidManager _hidManager;

    public SDL2Provider(IHidManager hidManager)
    {
        _hidManager = hidManager;
        // Initialize SDL2 Joystick subsystem (0x00000200u)
        SDLNative.SDL_Init(0x00000200u);
    }

    public IEnumerable<IDeviceInfo> DiscoverDevices()
    {
        var devices = new List<IDeviceInfo>();
        int count = SDLNative.SDL_NumJoysticks();

        for (int i = 0; i < count; i++)
        {
            // Use the system path for merging, fallback to GUID if path is unavailable
            var pathPtr = SDLNative.SDL_JoystickPathForIndex(i);
            string rawPath = Marshal.PtrToStringAnsi(pathPtr) ?? SDLNative.SDL_JoystickGetDeviceGUID(i).ToString();
            string name = Marshal.PtrToStringAnsi(SDLNative.SDL_JoystickNameForIndex(i)) ?? "Controller";

            // Get the SDL GUID (unique for this hardware model)
            Guid guid = SDLNative.SDL_JoystickGetDeviceGUID(i);
            string guidString = guid.ToString();

            // Use the HidManager to resolve this into a permanent ID
            string realHid = _hidManager.GetGenericHidId(guidString);
            
            devices.Add(new DeviceInfo
            {
                Name = name,
                HidId = realHid,
                Type = InputType.SDL2,
                Index = i,
                InstanceGuid = guidString
            });
        }

        return devices;
    }

    public GamepadState GetState(int internalIndex)
    {
        // IMPORTANT: Tell SDL to check the hardware for new data
        SDLNative.SDL_PumpEvents();
        
        var state = new GamepadState();
    
        // Open the joystick for this specific poll
        IntPtr joystick = SDLNative.SDL_JoystickOpen(internalIndex);
        if (joystick != IntPtr.Zero)
        {
            state.IsConnected = true;
            // Check a few common buttons (0, 1, 2, 3 are usually Square/Cross/Circle/Triangle)
            state.Buttons_A = SDLNative.SDL_JoystickGetButton(joystick, 0) != 0;
            state.Buttons_B = SDLNative.SDL_JoystickGetButton(joystick, 1) != 0;
        
            // Check sticks (Axis 0 and 1 are usually Left Stick X/Y)
            state.LeftStickX = SDLNative.SDL_JoystickGetAxis(joystick, 0);
            state.LeftStickY = SDLNative.SDL_JoystickGetAxis(joystick, 1);
        
            // Note: In a real app, we don't open/close every frame, 
            // but this is the simplest way for your first "Green Box" test!
            // Don't forget to close the handle or you'll leak memory!
            // We'll optimize this later, but for now:
            //SDLNative.SDL_JoystickClose(joystick);
        }
    
        return state;
    }
}