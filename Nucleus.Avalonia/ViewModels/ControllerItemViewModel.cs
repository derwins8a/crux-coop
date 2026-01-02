using CommunityToolkit.Mvvm.ComponentModel;
using Nucleus.Core.Models;

namespace Nucleus.Avalonia.ViewModels;

// A simple helper class for the UI icons
public partial class ControllerItemViewModel : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Name))] // Update Name if device changes
    [NotifyPropertyChangedFor(nameof(HidId))]
    private UserDevice _backingDevice;
    
// 2. Computed Properties: Stop storing copies of data!
    // Read directly from the BackingDevice so there is only one source of truth.
    public string Name => BackingDevice?.DisplayName ?? "Unknown Controller";
    public string HidId => BackingDevice?.HidId ?? string.Empty;
    public string InstanceGuid => BackingDevice?.HookGuid ?? string.Empty;
    public int Index => BackingDevice?.HookIndex ?? -1;

    // 3. UI State
    [ObservableProperty]
    private bool _isActive;

    // Call this from MainWindowViewModel.UpdateInputState()
    public void RefreshState()
    {
        if (BackingDevice == null) return;
        
        // Simple threshold check
        var state = BackingDevice.CurrentState;
        IsActive = state.Buttons_A || state.Buttons_B || state.Buttons_X || state.Buttons_Y;
    }
}