using System.Collections.Generic;
using System.Threading.Tasks;
using Nucleus.Abstractions;
using Nucleus.Abstractions.Interfaces;
using Nucleus.Abstractions.Models;

namespace Nucleus.Core.Services;

public class GameService : IGameService
{
    private readonly IGameScanner _scanner;
    private readonly List<IGameInfo> _discoveredGames = new();

    public IEnumerable<IGameInfo> DiscoveredGames => _discoveredGames;

    public GameService(IGameScanner scanner)
    {
        _scanner = scanner;
    }

    public async Task RefreshLibrary(string searchPath)
    {
        var games = await _scanner.ScanDirectory(searchPath);
        
        _discoveredGames.Clear();
        _discoveredGames.AddRange(games);
    }
}