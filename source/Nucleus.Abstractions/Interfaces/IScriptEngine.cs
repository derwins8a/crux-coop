using Nucleus.Abstractions.Models;
using Nucleus.Abstractions.Models.Scripting;

namespace Nucleus.Abstractions.Interfaces;

public interface IScriptEngine
{
    // Reads a .js file and turns it into a Metadata object
    GameHandlerMetadata InitializeHandler(string scriptPath);
    // Parses the "Header" of the script to get Game Name, Exe, etc.
    ScriptGame ParseMetadata(string scriptContent);

    // Runs the "Game.Play()" function for a specific player context
    ScriptContext RunPlaySession(string scriptContent, ScriptContext playerContext);
}