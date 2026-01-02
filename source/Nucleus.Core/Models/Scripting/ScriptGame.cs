// using Nucleus.Abstractions.Models;
//
// namespace Nucleus.Core.Models.Scripting;
//
// // This class maps to the "Game" global in JavaScript
// public class ScriptGame
// {
//     // Basic Metadata
//     public string ExecutableName { get; set; } = string.Empty;
//     public string GameName { get; set; } = string.Empty;
//     public string Guid { get; set; } = string.Empty;
//     public int MaxPlayers { get; set; } = 4;
//     
//     // Hooking / Shielding Options
//     public bool XInputEnabled { get; set; } = true;
//     public bool DInputEnabled { get; set; } = false;
//     public int HandlerInterval { get; set; } = 100;
//     
//     // Symlink Options (We'll implement the logic later, but the script needs the properties)
//     public bool SymlinkGame { get; set; } = false;
//     public bool SymlinkFolders { get; set; } = false;
//     
//     // The JavaScript function itself
//     public Action? Play { get; set; }
//
//     // Helper to extract data back to our Core models
//     public GameHandlerMetadata ToMetadata()
//     {
//         return new GameHandlerMetadata
//         {
//             GameTitle = GameName,
//             GameGuid = Guid,
//             ExecutableName = ExecutableName,
//             SupportsXInput = XInputEnabled
//         };
//     }
// }