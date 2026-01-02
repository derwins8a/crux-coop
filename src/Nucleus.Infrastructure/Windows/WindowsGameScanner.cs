using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Nucleus.Abstractions;
using Nucleus.Abstractions.Interfaces;
using Nucleus.Abstractions.Models;
using Nucleus.Core.Models;

namespace Nucleus.Infrastructure.Windows;

public class WindowsGameScanner : IGameScanner
{
    private readonly IScriptEngine _scriptEngine;
    private readonly string _handlersPath;

    public WindowsGameScanner(IScriptEngine scriptEngine)
    {
        _scriptEngine = scriptEngine;
        // Point this to your actual original Nucleus handlers folder
        _handlersPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "handlers");
    }
    
    public async Task<IEnumerable<IGameInfo>> ScanDirectory(string path)
    {
        return await Task.Run(() =>
        {
            var foundGames = new List<GameInfo>();
            if (!Directory.Exists(path) || !Directory.Exists(_handlersPath)) return foundGames;

            // 1. Load all available .js handlers first
            var handlerFiles = Directory.GetFiles(_handlersPath, "*.js");
            var supportedExes = new Dictionary<string, GameHandlerMetadata>();

            foreach (var handlerFile in handlerFiles)
            {
                var meta = _scriptEngine.InitializeHandler(handlerFile);
                if (!string.IsNullOrEmpty(meta.ExecutableName))
                {
                    // Map "SlimeRancher.exe" -> Metadata
                    supportedExes[meta.ExecutableName.ToLower()] = meta;
                }
            }

            // 2. Scan the disk for those specific EXEs
            var files = Directory.EnumerateFiles(path, "*.exe", SearchOption.AllDirectories);
            foreach (var file in files)
            {
                string fileName = Path.GetFileName(file).ToLower();
                if (supportedExes.TryGetValue(fileName, out var meta))
                {
                    foundGames.Add(new GameInfo
                    {
                        GameName = meta.Name,
                        ExePath = file,
                        HandlerId = Path.GetFileName(meta.HandlerPath)
                    });
                }
            }
            return foundGames;
        });
    }
}