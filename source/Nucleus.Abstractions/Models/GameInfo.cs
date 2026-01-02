namespace Nucleus.Abstractions.Models;

public class GameInfo : IGameInfo
{
    public string GameName { get; init; } = string.Empty;
    public string ExePath { get; init; } = string.Empty;
    public string IconPath { get; init; } = string.Empty;
    public string HandlerId { get; init; } = string.Empty; // This links to the .js file
    
    // Helper to get just the folder
    public string InstallDirectory => Path.GetDirectoryName(ExePath) ?? "";
}