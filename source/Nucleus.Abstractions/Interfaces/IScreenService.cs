using Nucleus.Abstractions.Models;

namespace Nucleus.Abstractions.Interfaces;

public interface IScreenService
{
    IEnumerable<MonitorInfo> GetAvailableMonitors();
}