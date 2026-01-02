using Nucleus.Abstractions.Models;

namespace Nucleus.Abstractions.Interfaces;

public interface IGameScanner
{
    // Scans a specific folder for executables
    Task<IEnumerable<IGameInfo>> ScanDirectory(string path);
}