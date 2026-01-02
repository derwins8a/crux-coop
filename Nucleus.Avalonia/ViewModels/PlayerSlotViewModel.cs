using CommunityToolkit.Mvvm.ComponentModel;

namespace Nucleus.Avalonia.ViewModels;

public partial class PlayerSlotViewModel : ViewModelBase
{
    [ObservableProperty]
    private int _playerIndex;

    [ObservableProperty]
    private ControllerItemViewModel? _assignedController;

    // Helper to show/hide the "Empty" text
    public bool IsEmpty => AssignedController == null;

    public PlayerSlotViewModel(int index)
    {
        PlayerIndex = index;
    }
}