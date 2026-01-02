namespace Nucleus.Abstractions.Interfaces;

public interface IHidManager
{
    /// <summary>
    /// Correlates an XInput index (0-15) to a physical Windows HID Device Path.
    /// </summary>
    string GetXInputHidId(uint userIndex);
    
    /// <summary>
    /// Gets a unique HID ID for a generic device (like SDL2/DirectInput).
    /// </summary>
    string GetGenericHidId(string instanceGuid);
}