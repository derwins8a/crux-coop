namespace Nucleus.Abstractions.Models;

public class GameHandlerMetadata
{
    // These match the properties commonly set in Nucleus scripts
    public string Name { get; set; } = string.Empty;
    public int MaxPlayers { get; set; }
    public string ExecutableName { get; set; } = string.Empty;
    public string SteamID { get; set; } = string.Empty;
    public bool SupportsKeyboard { get; set; }
    public string HandlerPath { get; set; } = string.Empty;
    public string GameTitle { get; set; } = string.Empty;
    public string GameGuid { get; set; } = string.Empty;
    public bool  SupportsXInput { get; set; }
    // We will add more properties (like Hook logic) as we progress
    // Nested Objects that Scripts expect
    public HookSettings Hooks { get; set; } = new();
    public SteamSettings Steam { get; set; } = new();
}

public class HookSettings
{
    public bool ForceFocus { get; set; }
    public bool HookFocus { get; set; }
    public bool SetWindowPos { get; set; }
}

public class SteamSettings
{
    public string SteamID { get; set; } = string.Empty;
}