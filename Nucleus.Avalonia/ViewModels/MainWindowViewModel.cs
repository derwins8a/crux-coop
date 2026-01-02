using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Nucleus.Abstractions.Interfaces;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Nucleus.Abstractions.Models;
using Nucleus.Abstractions.Models.Scripting;
using Nucleus.Core.Models;
using Nucleus.Core.Services;

namespace Nucleus.Avalonia.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IInputStateService _inputService;
    private readonly IDeviceService _deviceService;
    private readonly IGameService _gameService;
    private readonly IWindowService _windowService;
    private readonly INotificationService _notificationService; // ADD THIS
    private readonly IInjectionService _injectionService;
    private readonly IGameManager _gameManager;

    public ObservableCollection<ControllerItemViewModel> Controllers { get; } = new();

    // This list will hold our games for the UI
    public ObservableCollection<IGameInfo> MyGames { get; } = new();

    // The command the button will bind to
    public IAsyncRelayCommand ScanForGamesCommand { get; }

    // The collection of slots (Player 1, Player 2, etc.)
    public ObservableCollection<PlayerSlotViewModel> PlayerSlots { get; } = new();

    // The game currently selected by the user
    [ObservableProperty] private IGameInfo? _selectedGame;

    // Logic to initialize slots when a game is selected
    partial void OnSelectedGameChanged(IGameInfo? value)
    {
        PlayerSlots.Clear();
        if (value == null)
            return;

        // For now, let's just create 4 slots. 
        // Later we'll use meta.MaxPlayers from the ScriptEngine!
        for (int i = 1;
             i <= 4;
             i++)
        {
            PlayerSlots.Add(new PlayerSlotViewModel(i));
        }
    }

    // This method will be called when a drag-drop finishes
    public void AssignControllerToSlot(ControllerItemViewModel controller,
        PlayerSlotViewModel slot)
    {
        // 1. Remove controller from any other slot first (no duplicates!)
        foreach (var s in PlayerSlots)
        {
            if (s.AssignedController?.HidId == controller.HidId)
                s.AssignedController = null;
        }

        // 2. Assign to new slot
        slot.AssignedController = controller;
    }

    public ObservableCollection<MonitorViewModel> Monitors { get; } = new();

    public void InitializeScreens(IScreenService screenService)
    {
        var screens = screenService.GetAvailableMonitors();
        Monitors.Clear();
        foreach (var s in screens)
        {
            Monitors.Add(new MonitorViewModel(s));
        }
    }

    public MainWindowViewModel(IInputStateService inputService,
        IDeviceService deviceService,
        IGameService gameService,
        IWindowService windowService,
        INotificationService notificationService,
        IInjectionService injectionService,
        IGameManager gameManager)
    {
        _inputService = inputService;
        _deviceService = deviceService;
        _gameService = gameService;
        _windowService = windowService;
        _notificationService = notificationService;
        _injectionService = injectionService;
        _gameManager = gameManager;

        // Initialize the command
        ScanForGamesCommand = new AsyncRelayCommand(ScanForGames);

        // Set up the 30fps timer for input feedback
        var timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(33)
        };
        timer.Tick += (s,
            e) => UpdateInputState();
        timer.Start();

        // Also listen for when devices are plugged/unplugged
        _deviceService.DeviceListChanged += () => Dispatcher.UIThread.InvokeAsync(RefreshDeviceList);

        _deviceService.StartPolling();
        RefreshDeviceList();
    }

    private void RefreshDeviceList()
    {
        Controllers.Clear();
        foreach (var device in _deviceService.GetConnectedDevices())
        {
            Controllers.Add(new ControllerItemViewModel
            {
                BackingDevice = (UserDevice)device,
            });
        }
    }

    private void UpdateInputState()
    {
        _inputService.UpdateAllStates();
        foreach (var controller in Controllers)
        {
            controller.RefreshState(); // Propagates that state to the UI boolean
        }
    }

    // Call this from a Button in XAML
    public async Task ScanForGames()
    {
        // For testing, scan a specific folder (like your Steam library)
        await _gameService.RefreshLibrary(@"C:\Games");

        MyGames.Clear();
        foreach (var game in _gameService.DiscoveredGames)
        {
            MyGames.Add(game);
        }
    }
    
    // Keep a track of HWNDs we've already "homed" to prevent moving them twice
    private readonly HashSet<IntPtr> _processedWindows = new();

    [RelayCommand]
public async Task LaunchSession()
{
    _processedWindows.Clear();
    var activeZones = Monitors.SelectMany(m => m.Zones)
                       .Where(z => z.AssignedController != null).ToList();

    if (activeZones.Count == 0) return;

    // foreach (var zone in activeZones)
    // {
    //     // SNAPSHOT: We pull the values out NOW.
    //     // This prevents the "Controller 0" bug where Player 2 sees Player 1's data.
    //     int idx = zone.AssignedController!.Index;
    //     string guid = zone.AssignedController.InstanceGuid;
    //     string name = zone.AssignedController.Name;
    //     int ax = zone.AbsoluteX;
    //     int ay = zone.AbsoluteY;
    //     int zw = zone.Width;
    //     int zh = zone.Height;
    //
    //     // Pass the snapshots, not the object
    //     await LaunchInstance(idx, guid, name, ax, ay, zw, zh);
    //     
    //     await Task.Delay(2000); // 2 seconds to let Win11 Notepad settle
    // }
    
    
    
    // 1. Gather Players
    var activePlayers = Controllers
        .Where(c => c.BackingDevice != null) // Only active ones
        .Select(c => c.BackingDevice)
        .ToList();
    // 2. Load the Script (Mocking this for now)
    // In the real app, this comes from the "Games" list selection
    string scriptPath = Path.Combine(AppContext.BaseDirectory, "scripts", "test_handler.js");
    string scriptContent = await File.ReadAllTextAsync(scriptPath);

    var profile = new GameProfile
    {
        Id = "test-game",
        ScriptContent = scriptContent
    };

    // 3. HANDOFF TO BACKEND
    // The VM doesn't care about PIDs, Windows, or Hooks anymore.
    await _gameManager.Play(profile, activePlayers);
}

    private async Task LaunchInstance(int index, string guid, string name, int x, int y, int w, int h)
    {
        System.Diagnostics.Debug.WriteLine($"[LAUNCH] Player {name} | Slot {index}");

        // We use cmd.exe /k to keep the window open and give it a unique title
        // The unique title helps us ensure we aren't grabbing the same window twice.
        var startInfo = new ProcessStartInfo("mspaint.exe") 
        { 
            UseShellExecute = true 
        };
    
        Process? process = Process.Start(startInfo);
        if (process == null) return;

        IntPtr hwnd = IntPtr.Zero;

        // THE CLASS HUNTER:
        // Standard cmd.exe class name is "ConsoleWindowClass"
        for (int i = 0; i < 50; i++)
        {
            hwnd = _windowService.FindNewWindow("MSPaintApp", _processedWindows);
            if (hwnd != IntPtr.Zero) break;
            await Task.Delay(200);
        }

        if (hwnd != IntPtr.Zero)
        {
            _processedWindows.Add(hwnd);
            await Task.Delay(500); // Wait for console to initialize

            _windowService.StripWindowBorders(hwnd);
            _windowService.PositionWindow(hwnd, x, y, w, h);
            _windowService.PositionWindow(hwnd, x, y, w, h);

            int actualPid = _windowService.GetWindowProcessId(hwnd);
        
            if (actualPid == 0)
            {
                _notificationService.Error("Kernel Error", $"HWND {hwnd} has no PID.");
                return;
            }

            // Use the snapshotted index
            bool success = _injectionService.InjectHook(actualPid, index, guid, true);
        
            if (success)
                _notificationService.Success("Shielded", $"CMD Player {index} locked (PID {actualPid})");
            else
                _notificationService.Error("Hook Failed", $"PID {actualPid} injection failed.");
        }
        else
        {
            _notificationService.Error("Timeout", $"Could not capture CMD for Player {index}");
        }
    }
    
    [RelayCommand]
    public void ScanForControllers()
    {
        Controllers.Clear();
        var devices = _deviceService.GetConnectedDevices();

        foreach (var device in devices)
        {
            // FIX: You MUST cast to UserDevice and assign it here!
            if (device is UserDevice userDevice)
            {
                Controllers.Add(new ControllerItemViewModel 
                { 
                    BackingDevice = userDevice 
                });
            }
        }
    
        // Debugging: Print exactly what we found to the output
        foreach (var c in Controllers)
        {
            System.Diagnostics.Debug.WriteLine($"[UI] Found: {c.Name} | HID: {c.HidId}");
        }

        _notificationService.Success("Input", $"Found {Controllers.Count} active devices.");
    }
    
    [RelayCommand]
    public async Task TestScriptEngine()
    {
        try 
        {
            string scriptPath = Path.Combine(AppContext.BaseDirectory, "handlers", "test_handler.js");
            if (!File.Exists(scriptPath)) 
            {
                _notificationService.Error("Missing Script", "Please create test_handler.js");
                return;
            }

            string scriptContent = await File.ReadAllTextAsync(scriptPath);
        
            // 1. Test Metadata Parsing
            var engine = new JintScriptEngine();
            var metadata = engine.ParseMetadata(scriptContent);
        
            _notificationService.Success("Parsed", $"Game: {metadata.GameName} | Exe: {metadata.ExecutableName}");

            // 2. Test Play Context for Player 2 (ID 1)
            var context = new ScriptContext 
            { 
                PlayerID = 1, 
                Width = 1920, 
                Height = 1080 
            };

            var result = engine.RunPlaySession(scriptContent, context);
        
            _notificationService.Success("Executed", $"Arguments generated: {result.StartArguments}");
        
            // 3. Launch it?
            // Logic from previous steps, but using result.StartArguments!
        }
        catch (Exception ex)
        {
            _notificationService.Error("Script Error", ex.Message);
        }
    }
}