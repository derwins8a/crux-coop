using System;
using System.Diagnostics;
using Nucleus.Abstractions.Interfaces;
using Nucleus.Infrastructure.Windows.Interop;

namespace Nucleus.Infrastructure.Windows;

public class WindowsWindowService : IWindowService
{
    public void PositionWindow(IntPtr hwnd, int x, int y, int width, int height)
    {
        Win32Native.SetWindowPos(hwnd, IntPtr.Zero, x, y, width, height, Win32Native.SWP_NOZORDER | Win32Native.SWP_SHOWWINDOW);
    }

    public void StripWindowBorders(IntPtr hwnd)
    {
        uint style = Win32Native.GetWindowLongW(hwnd, Win32Native.GWL_STYLE);
        style &= ~(Win32Native.WS_CAPTION | Win32Native.WS_THICKFRAME | Win32Native.WS_MINIMIZEBOX | Win32Native.WS_MAXIMIZEBOX | Win32Native.WS_SYSMENU);
        
        Win32Native.SetWindowLongW(hwnd, Win32Native.GWL_STYLE, style);
        
        // Force refresh
        Win32Native.SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0, 
            Win32Native.SWP_NOZORDER | Win32Native.SWP_FRAMECHANGED | Win32Native.SWP_SHOWWINDOW);
    }

    public IntPtr GetWindowHandle(int processId)
    {
        IntPtr foundHandle = IntPtr.Zero;

        Win32Native.EnumWindows((hWnd, lParam) =>
        {
            Win32Native.GetWindowThreadProcessId(hWnd, out uint windowPid);
        
            // FIX: Must be the right PID AND must be a visible window
            if (windowPid == (uint)processId && Win32Native.IsWindowVisible(hWnd))
            {
                // Logic: Usually the main window has a title. 
                // This ignores invisible helper windows.
                if (Win32Native.GetWindowTextLengthW(hWnd) > 0)
                {
                    foundHandle = hWnd;
                    return false; 
                }
            }
            return true;
        }, IntPtr.Zero);

        return foundHandle;
    }
    
    public IntPtr GetWindowByClass(string className, HashSet<IntPtr> ignoreList)
    {
        IntPtr foundHandle = IntPtr.Zero;

        Win32Native.EnumWindows((hWnd, lParam) =>
        {
            // 1. Skip if we already processed this window
            if (ignoreList.Contains(hWnd)) return true;

            // 2. Check Class Name
            Span<char> buffer = stackalloc char[256];
            int length = Win32Native.GetClassNameW(hWnd, buffer, buffer.Length);
            string currentClass = buffer.Slice(0, length).ToString();

            if (currentClass.Equals(className, StringComparison.OrdinalIgnoreCase))
            {
                // 3. Must be visible to be a "real" game window
                if (Win32Native.IsWindowVisible(hWnd))
                {
                    foundHandle = hWnd;
                    return false; // Found it!
                }
            }
            return true;
        }, IntPtr.Zero);

        return foundHandle;
    }
    
    public IntPtr FindNewWindow(string className, HashSet<IntPtr> ignoreList)
    {
        IntPtr foundHandle = IntPtr.Zero;

        Win32Native.EnumWindows((hWnd, lParam) =>
        {
            if (ignoreList.Contains(hWnd)) return true;

            Span<char> buffer = stackalloc char[256];
            int length = Win32Native.GetClassNameW(hWnd, buffer, buffer.Length);
            string currentClass = buffer.Slice(0, length).ToString();

            if (currentClass.Equals(className, StringComparison.OrdinalIgnoreCase) && Win32Native.IsWindowVisible(hWnd))
            {
                foundHandle = hWnd;
                return false; 
            }
            return true;
        }, IntPtr.Zero);

        return foundHandle;
    }

    public int GetWindowProcessId(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero) return 0;

        // Retry up to 5 times to get the PID. Windows can be slow.
        for (int i = 0; i < 5; i++)
        {
            uint threadId = Win32Native.GetWindowThreadProcessId(hwnd, out uint pid);
            if (pid != 0) return (int)pid;
            Thread.Sleep(100);
        }
        return 0;
    }
}