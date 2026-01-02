using System.Drawing;

namespace Nucleus.Abstractions.Interfaces;

public interface IWindowManagementService
{
    // Hooks a process and moves it to the specified zone
    Task HookAndMove(int processId, Rectangle targetBounds, bool removeBorders);
}