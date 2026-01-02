using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Nucleus.Abstractions.Models;

namespace Nucleus.Avalonia.ViewModels;

public partial class MonitorViewModel : ObservableObject
{
    public MonitorInfo Info { get; }
    public ObservableCollection<DisplayZoneViewModel> Zones { get; } = new();

    [ObservableProperty] private int _currentMode = 0;

    public MonitorViewModel(MonitorInfo info)
    {
        Info = info;
        // Start with 1 full-screen zone
        CycleSplit();
    }

    [RelayCommand]
    public void CycleSplit()
    {
        CurrentMode = (CurrentMode + 1) % 7;
    
        // 1. Calculate in a TEMPORARY list (The Atomic Part)
        var tempZones = new List<DisplayZoneViewModel>();
    
        int cols = 1, rows = 1;
        switch (CurrentMode)
        {
            case 0: cols = 1; rows = 1; break;
            case 1: cols = 2; rows = 1; break;
            case 2: cols = 1; rows = 2; break;
            case 3: cols = 2; rows = 2; break;
            case 4: cols = 3; rows = 2; break;
            case 5: cols = 2; rows = 3; break;
            case 6: cols = 4; rows = 2; break;
        }

        int w = Info.Width / cols;
        int h = Info.Height / rows;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // We set all properties here, BEFORE adding to the visible collection
                tempZones.Add(new DisplayZoneViewModel {
                    ParentMonitor = Info,
                    Width = w, 
                    Height = h,
                    XOffset = c * w,
                    YOffset = r * h
                });
            }
        }

        // 2. SWAP: Clear the UI collection and fill it with the prepared list
        Zones.Clear();
        foreach (var zone in tempZones)
        {
            Zones.Add(zone);
        }
    }
}