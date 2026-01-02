// using Nucleus.Abstractions.Models;
//
// namespace Nucleus.Core.Models.Scripting;
//
// // This class maps to the "Context" global in JavaScript
// public class ScriptContext
// {
//     // INPUTS (Data we give TO the script)
//     public int PlayerID { get; set; }
//     public bool IsKeyboardPlayer { get; set; }
//     public string RootInstallFolder { get; set; } = string.Empty; // Where the real game is
//     public string UserProfilePath { get; set; } = string.Empty;
//     
//     // Window Data
//     public int Width { get; set; }
//     public int Height { get; set; }
//     public int X { get; set; }
//     public int Y { get; set; }
//
//     // OUTPUTS (Data the script gives back to US)
//     public string StartArguments { get; set; } = string.Empty;
//     public string HookLibraryPath { get; set; } = string.Empty;
//     
//     // Methods the script can call
//     public string GetFolder(string folderType)
//     {
//         // Simple mock for now. Real Nucleus maps this to MyDocuments, etc.
//         return folderType switch
//         {
//             "Documents" => Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
//             "GameFolder" => RootInstallFolder,
//             _ => ""
//         };
//     }
// }