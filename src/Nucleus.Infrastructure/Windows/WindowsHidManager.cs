using System.Management;
using System.Runtime.Versioning;
using Nucleus.Abstractions.Interfaces;

namespace Nucleus.Infrastructure.Windows;

[SupportedOSPlatform("windows")]
public class WindowsHidManager : IHidManager
{
    // Cache the IDs briefly so we don't hammer WMI 4 times in a row
    private List<string> _cachedXInputIds = new();
    private DateTime _lastCacheTime = DateTime.MinValue;

    public string GetXInputHidId(uint userIndex)
    {
        RefreshCache();

        // If we found a matching device, return its REAL path
        if (userIndex < _cachedXInputIds.Count)
        {
            return _cachedXInputIds[(int)userIndex];
        }

        // Fallback: If WMI fails, return a distinct dummy ID so the UI at least works
        return $"XINPUT_FALLBACK_{userIndex}";
    }

    private void RefreshCache()
    {
        // Only refresh every 2 seconds to keep performance high
        if ((DateTime.Now - _lastCacheTime).TotalSeconds < 2 && _cachedXInputIds.Count > 0) 
            return;

        _cachedXInputIds.Clear();
        try
        {
            // 1. Get EVERY device that has an "IG_" tag (Virtual XInput Devices)
            // This bypasses the "Is it IG_00 or IG_01?" guessing game.
            using var searcher = new ManagementObjectSearcher(
                "SELECT DeviceID FROM Win32_PNPEntity WHERE DeviceID LIKE '%&IG_%'");

            using var collection = searcher.Get();
            foreach (var device in collection)
            {
                string rawId = device["DeviceID"]?.ToString() ?? "";
                if (!string.IsNullOrEmpty(rawId))
                {
                    _cachedXInputIds.Add(NormalizeHidPath(rawId));
                }
            }

            // 2. Sort them. The XInput driver assigns IG_00, IG_01 sequentially.
            // Sorting ensures Index 0 gets IG_00, Index 1 gets IG_01, etc.
            _cachedXInputIds.Sort();
            _lastCacheTime = DateTime.Now;
        }
        catch 
        { 
            // WMI not available (rare)
        }
    }

    public string GetGenericHidId(string path) => NormalizeHidPath(path);

    private string NormalizeHidPath(string path)
    {
        if (string.IsNullOrEmpty(path)) return "UNKNOWN";

        // Standardize
        string normalized = path.ToUpper().Replace("#", "\\");

        // 1. Strip everything before "VID_" to match SDL2 (which often skips the bus prefix)
        int vidIndex = normalized.IndexOf("VID_", StringComparison.Ordinal);
        if (vidIndex != -1)
        {
            normalized = normalized.Substring(vidIndex);
        }

        // 2. Strip the XInput "&IG_" tag to match the Physical Device
        // This is what allows "Xbox Controller" to match "PS4 Controller"
        int igIndex = normalized.IndexOf("&IG_", StringComparison.Ordinal);
        if (igIndex != -1)
        {
            string part1 = normalized.Substring(0, igIndex);
            
            // Keep the unique instance ID after the IG tag
            int nextSlash = normalized.IndexOf('\\', igIndex);
            if (nextSlash != -1)
            {
                normalized = part1 + normalized.Substring(nextSlash);
            }
            else
            {
                normalized = part1;
            }
        }

        // 3. Strip trailing Interface GUIDs
        int guidIndex = normalized.IndexOf('{');
        if (guidIndex != -1)
        {
            normalized = normalized.Substring(0, guidIndex).TrimEnd('\\');
        }

        return normalized;
    }
}