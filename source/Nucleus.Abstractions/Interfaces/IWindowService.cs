using System;

namespace Nucleus.Abstractions.Interfaces;

public interface IWindowService
{
    // Moves and resizes a window based on window handle (IntPtr)
    void PositionWindow(IntPtr hwnd, int x, int y, int width, int height);

    // Strips borders/title bars for the "Nucleus" borderless look
    void StripWindowBorders(IntPtr hwnd);

    // Helper to find a window handle from a process ID
    IntPtr GetWindowHandle(int processId);

    IntPtr GetWindowByClass(string className, HashSet<IntPtr> ignoreList);
    int GetWindowProcessId(IntPtr hwnd);
    IntPtr FindNewWindow(string className, HashSet<IntPtr> ignoreList);
}