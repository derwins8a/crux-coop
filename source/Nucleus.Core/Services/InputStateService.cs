using System.Collections.Concurrent;
using Nucleus.Abstractions.Interfaces;
using Nucleus.Abstractions.Models;

namespace Nucleus.Core.Services;

public class InputStateService : IInputStateService
{
    private readonly IDeviceService _deviceService;
    private readonly IEnumerable<IHardwareProvider> _providers;
    
    // Thread-safe dictionary to store the latest state of every controller
    // We store the states in a thread-safe dictionary keyed by HID ID
    private readonly ConcurrentDictionary<string, GamepadState> _latestStates = new();

    public InputStateService(IDeviceService deviceService, IEnumerable<IHardwareProvider> providers)
    {
        _deviceService = deviceService;
        _providers = providers;
    }

    public void UpdateAllStates()
    {
        var connectedDevices = _deviceService.GetConnectedDevices();

        foreach (var device in connectedDevices)
        {
            // Find the provider that owns this device (XInput or SDL2)
            // Use the property from the interface! 
            // No need to reference 'XInputProvider' or 'Infrastructure' anymore.
            // Find the provider that matches this user device
            var provider = _providers.FirstOrDefault(p => p.ProvidedType == device.PrimaryProvider.Type);
            if (provider != null)
            {
                device.CurrentState = provider.GetState(device.PrimaryProvider.Index);
                _latestStates[device.HidId] = device.CurrentState;
            }
        }
    }

    public GamepadState GetState(string hidId) 
        => _latestStates.TryGetValue(hidId, out var state) ? state : new GamepadState { IsConnected = false };
}