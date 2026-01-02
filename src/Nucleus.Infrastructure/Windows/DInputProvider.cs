using SharpDX.DirectInput;
using Nucleus.Abstractions.Interfaces;
using Nucleus.Abstractions.Models;
using Nucleus.Core.Models;

namespace Nucleus.Infrastructure.Windows;

public class DInputProvider : IHardwareProvider
{
    private readonly DirectInput _directInput = new();
    private readonly IHidManager _hidManager;

    public DInputProvider(IHidManager hidManager)
    {
        _hidManager = hidManager;
    }

    public InputType ProvidedType => InputType.DirectInput;

    public IEnumerable<IDeviceInfo> DiscoverDevices()
    {
        var devices = new List<IDeviceInfo>();

        // 1. Ask DirectX for all attached Gamepads/Joysticks
        var instances = _directInput.GetDevices(DeviceClass.GameControl, DeviceEnumerationFlags.AttachedOnly);

        foreach (var instance in instances)
        {
            // 2. DirectInput controllers use a unique InstanceGuid
            string guid = instance.InstanceGuid.ToString();

            devices.Add(new DeviceInfo
            {
                Name = instance.InstanceName,
                InstanceGuid = guid,
                HidId = _hidManager.GetGenericHidId(guid),
                Type = InputType.DirectInput, // Ensure this exists in your InputType enum
                Index = -1, // DInput doesn't use 0-3 indices like XInput
                IsConnected = true
            });
        }

        return devices;
    }

    public GamepadState GetState(int internalIndex)
    {
        var state = new GamepadState();
    
        return state;
    }
}