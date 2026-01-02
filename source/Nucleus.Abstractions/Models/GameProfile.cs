namespace Nucleus.Abstractions.Models;

public class GameProfile
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string ScriptContent { get; set; } = ""; // Added
}

public class PlayerInfo
{
    public int PlayerIndex { get; set; }
    public string? ControllerHidId { get; set; }
    public bool IsKeyboard { get; set; }
}

public class SessionProfile
{
    public string GameId { get; set; } = string.Empty;
    public List<PlayerInfo> Players { get; } = new();
}