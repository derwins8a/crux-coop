// src/Nucleus.Abstractions/IDeviceService.cs

using Nucleus.Abstractions.Models;

namespace Nucleus.Abstractions.Interfaces;

public interface IDeviceService
{
    // Notify when a controller or keyboard is plugged/unplugged
    event Action DeviceListChanged;
    
    // Start the background polling loop
    void StartPolling();
    void StopPolling();

    // Get the current state of all devices
    IEnumerable<IUserDevice> GetConnectedDevices();
}