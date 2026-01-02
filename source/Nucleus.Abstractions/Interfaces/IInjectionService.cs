namespace Nucleus.Abstractions.Interfaces;

public interface IInjectionService
{
    /// <param name="processId">The PID of the game instance</param>
    /// <param name="controllerIndex">The 0-based index of the controller (XInput)</param>
    /// <param name="hideOtherControllers">If true, the game sees only ONE controller</param>
    bool InjectHook(int processId, int controllerIndex, string instanceGuid, bool hideOtherControllers);
}