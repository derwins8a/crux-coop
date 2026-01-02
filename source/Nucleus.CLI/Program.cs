using Microsoft.Extensions.DependencyInjection;
using Nucleus.Abstractions.Interfaces;
using Nucleus.Core;
using Nucleus.Infrastructure.Windows; // Only for the CLI on Windows

// 1. Setup DI
var services = new ServiceCollection();

// 2. Add the shared Engine
services.AddNucleusEngine();

// 3. Add Infrastructure (This is where you handle OS bias)
if (OperatingSystem.IsWindows())
{
    services.AddSingleton<IPlatformService, WindowsPlatformService>();
}
else
{
    // services.AddSingleton<IPlatformService, LinuxPlatformService>();
}

// 4. Build and Run
var serviceProvider = services.BuildServiceProvider();
var engine = serviceProvider.GetRequiredService<IGameManager>();

// Example: nucleus add <path>
Console.WriteLine("Nucleus CLI Engine Ready.");