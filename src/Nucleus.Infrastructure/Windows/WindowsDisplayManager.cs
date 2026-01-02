using System.Runtime.Versioning;
using Nucleus.Abstractions.Models;

namespace Nucleus.Infrastructure.Windows;

[SupportedOSPlatform("windows")]
public class WindowsDisplayManager
{
    public IEnumerable<MonitorInfo> GetMonitors()
    {
        // We use the Win32 'EnumDisplayMonitors' via P/Invoke
        // For now, we can use Avalonia's built-in Screen detection to stay Sharp!
        return new List<MonitorInfo>(); // Placeholder for implementation
    }
}