using Nucleus.Abstractions.Models;

namespace Nucleus.Core.Models;

public class UserDevice : IUserDevice
{
    public string DisplayName { get; set; } = "Unknown Device";
    
    // The device we use for Input/Hooking (Prefer XInput)
    public IDeviceInfo PrimaryProvider { get; set; }
    
    // The device we use for Metadata/GUIDs (Prefer SDL2)
    public IDeviceInfo? SecondaryProvider { get; set; }

    // Helpers for the ViewModel
    public bool IsXInput => PrimaryProvider.Type == InputType.XInput;
    public InputType InputType { get; }

    public bool IsConnected { get; set; }
    // LIVE STATE: This is what the UI will use to light up the boxes
    public GamepadState CurrentState { get; set; } = new();

    public string HidId => PrimaryProvider.HidId;
    public int HookIndex => IsXInput ? PrimaryProvider.Index : -1;
    
    // If we have a Secondary provider (SDL2), use its GUID. 
    // Otherwise, we have no GUID (Virtual XInput).
    public string HookGuid => SecondaryProvider?.InstanceGuid ?? string.Empty;
}