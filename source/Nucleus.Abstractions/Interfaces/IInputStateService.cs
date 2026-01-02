using Nucleus.Abstractions.Models;

namespace Nucleus.Abstractions.Interfaces;

public interface IInputStateService
{
    /// <summary>
    /// Commands the service to query all hardware providers for fresh data.
    /// Usually called once per frame/tick.
    /// </summary>
    void UpdateAllStates();

    /// <summary>
    /// Gets the cached state for a specific controller by its unique HID ID.
    /// </summary>
    GamepadState GetState(string hidId);
}