namespace Nucleus.Abstractions.Models;

public interface IDeviceInfo
{
    string Name { get; }      // e.g., "Xbox Controller"
    string HidId { get; }      // The unique "Hardware Path"
    string InstanceGuid { get; } // For SDL2/DirectInput
    InputType Type { get; }         // XInput, SDL2, etc.
    int Index { get; }      // The index used by the low-level API (0, 1, 2...)
    bool IsConnected { get; }
}