// src/Nucleus.Avalonia/Views/MainWindow.axaml.cs
using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Microsoft.Extensions.DependencyInjection; // Required for .GetService
using Nucleus.Abstractions.Interfaces;
using Nucleus.Avalonia.Services;
using Nucleus.Avalonia.ViewModels;
using System.Text.Json;

using Avalonia.Layout;

namespace Nucleus.Avalonia.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        // Access the property we just created in App.axaml.cs
        var app = Application.Current as App;
        
        // Get the notification service and tell it to use THIS window to draw popups
        var notificationService = app?.ServiceProvider?.GetService<INotificationService>() as AvaloniaNotificationService;
        notificationService?.SetHost(this);
        
        // Test it!
        notificationService?.Success("Connected", "Notification system is online.");
    }
    
    // 1. START DRAG: Called when you click a Controller on the left
    private async void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var border = sender as Border;
        if (border?.DataContext is ControllerItemViewModel controller)
        {
            // Create the "Package" to drag
            var dragData = new DataTransfer();
            var dragItem = new DataTransferItem();
            var dataFormat = DataFormat.CreateBytesApplicationFormat("Controller");
            dragItem.Set(DataFormat.Text, controller.HidId);
            dragData.Add(dragItem);

            // Start the drag operation
            await DragDrop.DoDragDropAsync(e, dragData, DragDropEffects.Copy | DragDropEffects.Move);
        }
    }

    // 2. DROP: Called when you drop onto a Cyan Zone on the right
    private void OnZoneDrop(object? sender, DragEventArgs e)
    {
        // Unwrap the data
        var droppedHidId = e.DataTransfer.TryGetValue(DataFormat.Text);
        var border = sender as Border;
        var zone = border?.DataContext as DisplayZoneViewModel;

        if (!string.IsNullOrEmpty(droppedHidId) && zone != null)
        {
            // Assign the controller to this zone
            var mainVm = (MainWindowViewModel)this.DataContext!;
            var controller = mainVm.Controllers.FirstOrDefault(c => c.HidId == droppedHidId);
            zone.AssignedController = controller;
            
            // Optional: Print to debug to verify it worked
            System.Diagnostics.Debug.WriteLine($"Assigned {controller.Name} to Zone {zone.Id}");
        }
    }
}