using Nucleus.Abstractions.Models;

namespace Nucleus.Abstractions.Interfaces;

public interface IGameService
{
    IEnumerable<IGameInfo> DiscoveredGames { get; }
    Task RefreshLibrary(string searchPath);
}