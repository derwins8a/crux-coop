using System;

namespace Nucleus.Abstractions.Models.Scripting;

public class ScriptGame
{
    public string ExecutableName { get; set; } = string.Empty;
    public string GameName { get; set; } = string.Empty;
    public string Guid { get; set; } = string.Empty;
    public int MaxPlayers { get; set; } = 4;
    
    public bool XInputEnabled { get; set; } = true;
    public bool DInputEnabled { get; set; } = false;
    public int HandlerInterval { get; set; } = 100;

    // This is valid in Abstractions because 'Action' is a System type
    public Action? Play { get; set; }
}