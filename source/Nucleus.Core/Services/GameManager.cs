using Nucleus.Abstractions.Interfaces;
using Nucleus.Abstractions.Models;
using Nucleus.Core.Models;
using System.Diagnostics;
using Nucleus.Abstractions.Models.Scripting;

namespace Nucleus.Core.Services;

public class GameManager : IGameManager
{
    private readonly IScriptEngine _scriptEngine;
    private readonly IWindowService _windowService;
    private readonly IInjectionService _injectionService;
    private readonly INotificationService _notificationService;
    private readonly IInputStateService _inputService;

    // Track running processes so we can close them later
    private readonly List<Process> _runningProcesses = new();
    private readonly HashSet<IntPtr> _processedWindows = new();

    public GameManager(
        IScriptEngine scriptEngine,
        IWindowService windowService,
        IInjectionService injectionService,
        INotificationService notificationService,
        IInputStateService inputService)
    {
        _scriptEngine = scriptEngine;
        _windowService = windowService;
        _injectionService = injectionService;
        _notificationService = notificationService;
        _inputService = inputService;
    }

    public async Task Play(GameProfile profile, IEnumerable<IUserDevice> players)
    {
        _runningProcesses.Clear();
        _processedWindows.Clear();

        // 1. Load the Script Metadata
        // In the future, 'profile' will contain the actual script content.
        // For now, we assume profile.ScriptContent is populated.
        var gameMeta = _scriptEngine.ParseMetadata(profile.ScriptContent);
        var playerList = players.ToList();
        _notificationService.Success("Engine", $"Starting {gameMeta.GameName} for {playerList.Count} players...");
        
        // 2. The Launch Loop
        for (int i = 0; i < playerList.Count; i++)
        {
            var player = playerList[i];
            
            // Context setup (The data we send TO the script)
            var context = new ScriptContext
            {
                PlayerID = i,
                IsKeyboardPlayer = false, // TODO: Add keyboard logic later
                Width = 1920 / 2, // Mock splitting for now
                Height = 1080,
                X = (i == 0) ? 0 : 960,
                Y = 0,
                RootInstallFolder = "C:\\Windows\\System32" // Mock folder
            };

            // 3. EXECUTE SCRIPT: Get the custom arguments for this player
            // This runs the JS 'Game.Play()' function!
            context = _scriptEngine.RunPlaySession(profile.ScriptContent, context);

            await LaunchPlayer(player, gameMeta, context);

            // Wait interval defined in script (or default 2s)
            int delay = gameMeta.HandlerInterval > 0 ? gameMeta.HandlerInterval : 2000;
            await Task.Delay(delay);
        }
    }

    private async Task LaunchPlayer(IUserDevice player, ScriptGame game, ScriptContext context)
    {
        // 4. PREPARE PROCESS
        // Use data FROM the script (ExecutableName, StartArguments)
        var startInfo = new ProcessStartInfo
        {
            FileName = game.ExecutableName, // e.g. "notepad.exe"
            Arguments = context.StartArguments,
            UseShellExecute = true,
            WorkingDirectory = context.RootInstallFolder
        };

        var process = Process.Start(startInfo);
        if (process == null) return;
        _runningProcesses.Add(process);

        // 5. WINDOW HUNTING
        // Use the script's 'ExecutableName' or a specific WindowClass if added to JS later.
        // For now, we assume the window class relates to the exe (e.g. Notepad -> "Notepad")
        // NOTE: We might need to add 'Game.WindowClassName' to JS to make this robust.
        IntPtr hwnd = IntPtr.Zero;
        string searchClass = game.ExecutableName.Contains("notepad") ? "Notepad" : "ConsoleWindowClass";

        for (int i = 0; i < 50; i++)
        {
            hwnd = _windowService.FindNewWindow(searchClass, _processedWindows);
            if (hwnd != IntPtr.Zero) break;
            await Task.Delay(200);
        }

        if (hwnd != IntPtr.Zero)
        {
            _processedWindows.Add(hwnd);
            await Task.Delay(500);

            // 6. SETUP WINDOW
            _windowService.StripWindowBorders(hwnd);
            _windowService.PositionWindow(hwnd, context.X, context.Y, context.Width, context.Height);

            // 7. INJECT HOOK
            // We use the 'UserDevice' info we cleaned up earlier!
            int pid = _windowService.GetWindowProcessId(hwnd);
            
            if (pid != 0)
            {
                _injectionService.InjectHook(
                    pid, 
                    player.HookIndex, 
                    player.HookGuid, 
                    game.XInputEnabled // Script decides if we shield!
                );
                
                _notificationService.Success("Spawned", $"Player {context.PlayerID} ready.");
            }
        }
    }
}