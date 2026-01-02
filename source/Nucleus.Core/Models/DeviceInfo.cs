using Nucleus.Abstractions.Models;

namespace Nucleus.Core.Models;

public class DeviceInfo : IDeviceInfo
{
    public string Name { get; init; } = string.Empty;
    public string HidId { get; init; } = string.Empty;
    public string InstanceGuid { get; init; } = string.Empty;
    public InputType Type { get; init; } // "XInput", "DirectInput", etc.
    public int Index { get; init; }
    public bool IsConnected { get; set; } = true;
    
    // We add a custom Equals check so the DeviceService can tell
    // if a controller is actually new or just the same one from the last second.
    public override bool Equals(object? obj)
    {
        if (obj is not DeviceInfo other) return false;
        return HidId == other.HidId;
    }

    public override int GetHashCode() => HashCode.Combine(HidId, Type);
    
    public override string ToString() => $"{Name} [{Type}]";
}