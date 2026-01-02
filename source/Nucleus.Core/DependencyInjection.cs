using Microsoft.Extensions.DependencyInjection;
using Nucleus.Abstractions;
using Nucleus.Abstractions.Interfaces;
using Nucleus.Core.Services;

namespace Nucleus.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddNucleusEngine(this IServiceCollection services)
    {
        // 1. High-Level Core Logic (The Brains)
        services.AddSingleton<IGameManager, GameManager>();
        services.AddSingleton<IScriptRunner, ScriptRunner>();
        services.AddSingleton<IProfileService, ProfileService>();
        
        // 2. Add high-level engine services here
        // services.AddTransient<ILaunchSequence, StandardLaunchSequence>();

        return services;
    }
}