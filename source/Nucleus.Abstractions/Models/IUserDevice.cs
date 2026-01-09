namespace Nucleus.Abstractions.Models;

public interface IUserDevice
{
    public string DisplayName { get; set; }
    
    // The device we use for Input/Hooking (Prefer XInput)
    public IDeviceInfo PrimaryProvider { get; set; }
    
    // The device we use for Metadata/GUIDs (Prefer SDL2)
    public IDeviceInfo? SecondaryProvider { get; set; }

    // Helpers for the ViewModel
    public bool IsXInput => PrimaryProvider.Type == InputType.XInput;
    
    public InputType InputType { get; }
    
    public bool IsConnected { get; set; }
    
    public GamepadState CurrentState { get; set; }

    public string HidId { get;}
    public int HookIndex { get;  }
    
    // If we have a Secondary provider (SDL2), use its GUID. 
    // Otherwise, we have no GUID (Virtual XInput).
    public string HookGuid { get; }
}