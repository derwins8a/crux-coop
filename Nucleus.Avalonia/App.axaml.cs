using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Nucleus.Abstractions.Interfaces;
using Nucleus.Abstractions.Models;
using Nucleus.Avalonia.Services;
using Nucleus.Avalonia.ViewModels;
using Nucleus.Avalonia.Views;
using Nucleus.Core;
using Nucleus.Core.Services;
using Nucleus.Infrastructure.Windows;

namespace Nucleus.Avalonia;

public partial class App : Application
{   
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    // Store the provider here so it's accessible via (Application.Current as App).ServiceProvider
    public IServiceProvider? ServiceProvider { get; private set; }
        
    public override void OnFrameworkInitializationCompleted()
    {
        // 1. Setup DI
        var services = new ServiceCollection();
    
        // 2. Add Shared Engine & OS Logic
        services.AddNucleusEngine();
            
        if (OperatingSystem.IsWindows()) {
            // --- 1. Infrastructure (Windows Muscles) ---
            services.AddSingleton<IPlatformService, WindowsPlatformService>();
            services.AddSingleton<IHidManager, WindowsHidManager>();
            services.AddSingleton<IHardwareProvider, SDL2Provider>();
            services.AddSingleton<IHardwareProvider, XInputProvider>();
            services.AddSingleton<IHardwareProvider, DInputProvider>();
            services.AddSingleton<IGameScanner, WindowsGameScanner>();
            services.AddSingleton<IWindowService, WindowsWindowService>();
            services.AddSingleton<IInjectionService, WindowsInjectionService>();
        }
        else {
            // services.AddSingleton<IPlatformService, LinuxPlatformService>();
        }
            
        // --- 2. Core (The Brains) ---
        // Note: DeviceService automatically gets the list of IHardwareProviders!
        services.AddSingleton<IDeviceService, DeviceService>();
    
        // Note: InputStateService gets BOTH the DeviceService AND the Providers!
        services.AddSingleton<IInputStateService, InputStateService>();

        services.AddSingleton<IGameService, GameService>();
        services.AddSingleton<IScriptEngine, JintScriptEngine>();
            
        // --- 3. UI Helpers ---
        services.AddSingleton<INotificationService, AvaloniaNotificationService>();
        services.AddSingleton<IScreenService, AvaloniaScreenService>();

        // 4. ADD THIS: Register the ViewModel itself!
        services.AddTransient<MainWindowViewModel>();
            
        ServiceProvider = services.BuildServiceProvider();
        
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {   
            // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
            // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
            DisableAvaloniaDataAnnotationValidation();
            // 1. Create the Window first
            var mainWindow = new MainWindow();

            // 2. Setup the Screen Service with that window
            var screenService = new AvaloniaScreenService(mainWindow);

            // 3. Setup the ViewModel (Manually for now to ensure it works)
            // Note: Replace these with your actual constructor params if you have more
            var vm = ServiceProvider.GetRequiredService<MainWindowViewModel>();
            
            // 4. Initialize the screens
            vm.InitializeScreens(screenService);

            // 5. Connect them
            mainWindow.DataContext = vm;
            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}