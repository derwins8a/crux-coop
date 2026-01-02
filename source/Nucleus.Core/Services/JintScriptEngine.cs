using Jint;
using Nucleus.Abstractions.Interfaces;
using Nucleus.Abstractions.Models;
using Nucleus.Abstractions.Models.Scripting;

namespace Nucleus.Core.Services;

public class JintScriptEngine : IScriptEngine
{
    private readonly Engine _engine;
    private ScriptGame _gameContainer = new();
    public JintScriptEngine()
    {
        _engine = new Engine(cfg => cfg.AllowClr());
        
        // Register the "Game" global immediately so metadata parsing works
        _engine.SetValue("Game", _gameContainer);
    }
    // 1. Parse the script just to get the Game Name/GUID/Exe
    public ScriptGame ParseMetadata(string scriptContent)
    {
        // Reset container
        _gameContainer = new ScriptGame();
        _engine.SetValue("Game", _gameContainer);
        
        // Execute the script. 
        // This runs lines like: Game.ExecutableName = "cod.exe";
        _engine.Execute(scriptContent);
        
        return _gameContainer;
    }

    // 2. Run the "Play" function for a specific player
    public ScriptContext RunPlaySession(string scriptContent, ScriptContext playerContext)
    {
        // 1. Reset the engine state
        _gameContainer = new ScriptGame(); 
        _engine.SetValue("Game", _gameContainer);

        // 2. Load the script (This runs 'Game.Play = function()...')
        // Jint automatically converts the JS function into the C# Action delegate here.
        _engine.Execute(scriptContent);

        // 3. Inject the Context
        _engine.SetValue("Context", playerContext);

        // 4. THE SHARP FIX: Invoke the delegate directly!
        // We don't use _engine.GetValue("Game").Get("Play").Call() anymore.
        if (_gameContainer.Play == null)
        {
            throw new Exception("Script is missing 'Game.Play' assignment.");
        }

        // This runs the JS function safely
        _gameContainer.Play.Invoke(); 

        return playerContext;
    }
    public GameHandlerMetadata InitializeHandler(string scriptPath)
    {
        var metadata = new GameHandlerMetadata { HandlerPath = scriptPath };
        var engine = new Engine();

        try
        {
            engine.SetValue("Game", metadata);
            string script = File.ReadAllText(scriptPath);
            engine.Execute(script);
        }
        catch (Exception ex)
        {
            // For now, let's just log it and return a "Broken" metadata
            // so the scanner can keep moving.
            Console.WriteLine($"[Script Error] {Path.GetFileName(scriptPath)}: {ex.Message}");
            metadata.Name = $"Error: {Path.GetFileNameWithoutExtension(scriptPath)}";
        }

        return metadata;
    }
}