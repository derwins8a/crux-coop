using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Nucleus.Abstractions.Models;

namespace Nucleus.Avalonia.ViewModels;

public partial class DisplayZoneViewModel : ObservableObject
{
    // Add a unique ID to prevent ghosting/recycling issues
    public Guid Id { get; } = Guid.NewGuid();
    
    // The original physical monitor this zone belongs to
    public MonitorInfo ParentMonitor { get; set; } = null!;
    // Coordinates relative to the Monitor top-left (0,0)
    // Use ObservableProperty so the UI 'sees' the values during the Add() loop
    [ObservableProperty] private int _xOffset;
    [ObservableProperty] private int _yOffset;
    [ObservableProperty] private int _width;
    [ObservableProperty] private int _height;

    [ObservableProperty]
    private ControllerItemViewModel? _assignedController;
    
    public int AbsoluteX => ParentMonitor.X + XOffset;
    public int AbsoluteY => ParentMonitor.Y + YOffset;
}