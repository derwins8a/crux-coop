namespace Nucleus.Abstractions.Models.Scripting;

public class ScriptContext
{
    public int PlayerID { get; set; }
    public bool IsKeyboardPlayer { get; set; }
    public string RootInstallFolder { get; set; } = string.Empty;
    public string UserProfilePath { get; set; } = string.Empty;
    
    public int Width { get; set; }
    public int Height { get; set; }
    public int X { get; set; }
    public int Y { get; set; }

    public string StartArguments { get; set; } = string.Empty;
    public string HookLibraryPath { get; set; } = string.Empty;
}