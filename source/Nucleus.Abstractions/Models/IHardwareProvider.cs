namespace Nucleus.Abstractions.Models;

public interface IHardwareProvider
{
    // NEW: Tells the Core which category this provider handles
    InputType ProvidedType { get; }
    // Returns a list of controllers found by this specific API (XInput, SDL2, etc.)
    IEnumerable<IDeviceInfo> DiscoverDevices();
    
    // NEW: Gets the current button/stick state for a device
    GamepadState GetState(int internalIndex);
}