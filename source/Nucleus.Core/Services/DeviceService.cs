using Nucleus.Abstractions.Interfaces;
using Nucleus.Abstractions.Models;
using Nucleus.Core.Models;

namespace Nucleus.Core.Services;

public class DeviceService : IDeviceService
{
    private readonly IEnumerable<IHardwareProvider> _providers;
    
    // UI sees this Clean List
    private List<UserDevice> _userDevices = new();
    
    // We keep this if we ever need raw access
    private List<IDeviceInfo> _rawDevices = new();
    
    public event Action? DeviceListChanged;
    
    // The "Stop Sign" controller
    private CancellationTokenSource? _cts;
    
    // The background task itself
    private Task? _pollingTask;

    // The DI container will inject every provider you register (XInput, SDL2, etc.)
    public DeviceService(IEnumerable<IHardwareProvider> providers)
    {
        _providers = providers;
    }
    
    public void StartPolling()
    {
        // 1. If we are already polling, don't start a second one
        if (_pollingTask != null && !_pollingTask.IsCompleted) return;

        // 2. Create a new "Stop Sign"
        _cts = new CancellationTokenSource();

        // 3. Start the loop in the background
        // We pass the Token to the loop so it knows when to quit
        _pollingTask = Task.Run(() => PollLoop(_cts.Token), _cts.Token);
    }

    public void StopPolling()
    {
        // 1. Tell the "Stop Sign" to activate
        _cts?.Cancel();

        // 2. Clean up resources
        _cts?.Dispose();
        _cts = null;
        
        // At this point, the PollLoop will see the cancellation and exit gracefully.
    }

    private async Task PollLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try 
            {
                if (CheckHardware())
                {
                    // Something changed! Notify the UI or CLI
                    DeviceListChanged?.Invoke();
                }

                // Wait 1 second, but wake up immediately if StopPolling is called
                await Task.Delay(1000, token); 
            }
            catch (OperationCanceledException)
            {
                // This happens when StopPolling is called during the Delay
                break; 
            }
        }
    }

    private bool CheckHardware()
    {
        var scanResults = new List<IDeviceInfo>();
        foreach (var provider in _providers)
        {
            scanResults.AddRange(provider.DiscoverDevices());
        }
        
        // Logic Check: Did anything actually change in the raw list?
        // (We implement a simple hash check or count check here to avoid spamming UI)
        if (AreListsEqual(_rawDevices, scanResults)) return false;
        
        _rawDevices = scanResults;
        _userDevices = CoalesceDevices(_rawDevices);
        return true;
    }

    private List<UserDevice> CoalesceDevices(List<IDeviceInfo> raw)
    {
        var final = new List<UserDevice>();

        // 1. Separate the flock
        var xInputs = raw.Where(d => d.Type == InputType.XInput).ToList();
        var others = raw.Where(d => d.Type != InputType.XInput).ToList();

        // 2. Process XInput (The VIPs)
        foreach (var xDev in xInputs)
        {
            // Try to find a matching SDL2 device (Native Xbox Controller)
            var match = others.FirstOrDefault(d => d.HidId == xDev.HidId);
            
            if (match != null)
            {
                others.Remove(match); // It's claimed!
            }

            final.Add(new UserDevice
            {
                // If we matched, use the nice SDL2 name. Else use XInput name.
                DisplayName = match?.Name ?? xDev.Name, 
                PrimaryProvider = xDev,
                SecondaryProvider = match
            });
        }

        // 3. Process Remaining (The "Others")
        // This is the "Sharp" deduplication for DS4Windows.
        foreach (var other in others)
        {
            // HEURISTIC: If we have XInput devices present, 
            // and this 'other' device is a standard Gamepad, 
            // we assume it is the "Ghost" of an XInput device we couldn't link by ID.
            if (xInputs.Count > 0 && IsGamepad(other))
            {
                // Skip it. It's likely the Physical PS4 controller behind the Virtual Xbox.
                // This cleans the UI.
                continue; 
            }

            // It's a Flight Stick, Wheel, or we have no XInput devices at all.
            final.Add(new UserDevice
            {
                DisplayName = other.Name,
                PrimaryProvider = other,
                SecondaryProvider = null
            });
        }

        return final;
    }

    private bool IsGamepad(IDeviceInfo dev)
    {
        // Simple name check for now. 
        // In the future, we can check SDL2 DeviceType enum.
        var n = dev.Name.ToLower();
        return n.Contains("controller") || n.Contains("gamepad") || n.Contains("joypad");
    }

    public IEnumerable<IUserDevice> GetConnectedDevices() => _userDevices;

    // Helper for polling
    private bool AreListsEqual(List<IDeviceInfo> a, List<IDeviceInfo> b)
    {
        if (a.Count != b.Count) return false;
        // Simple check: do we have the same HID IDs?
        var aIds = a.Select(x => x.HidId).OrderBy(k => k);
        var bIds = b.Select(x => x.HidId).OrderBy(k => k);
        return aIds.SequenceEqual(bIds);
    }
}