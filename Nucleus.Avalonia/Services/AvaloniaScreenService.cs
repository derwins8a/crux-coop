using System.Collections.Generic;
using Avalonia.Controls;
using Nucleus.Abstractions;
using Nucleus.Abstractions.Interfaces;
using Nucleus.Abstractions.Models;

namespace Nucleus.Avalonia.Services;

public class AvaloniaScreenService : IScreenService
{
    private readonly Window _mainWindow;

    public AvaloniaScreenService(Window mainWindow)
    {
        _mainWindow = mainWindow;
    }

    public IEnumerable<MonitorInfo> GetAvailableMonitors()
    {
        var screens = _mainWindow.Screens.All;
        var monitors = new List<MonitorInfo>();

        for (int i = 0; i < screens.Count; i++)
        {
            var s = screens[i];
            monitors.Add(new MonitorInfo
            {
                Index = i,
                X = s.Bounds.X,
                Y = s.Bounds.Y,
                Width = s.Bounds.Width,
                Height = s.Bounds.Height,
                IsPrimary = s.IsPrimary
            });
        }
        return monitors;
    }
}