using System.Security.Principal;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using EasyHook;
using Nucleus.Abstractions.Interfaces;

namespace Nucleus.Infrastructure.Windows;

[SupportedOSPlatform("windows")]
public partial class WindowsInjectionService : IInjectionService
{
    // Direct P/Invoke to EasyHook's native engine to bypass BinaryFormatter
    [LibraryImport("EasyHook64.dll", EntryPoint = "RhInjectLibrary")]
    public static partial int RhInjectLibrary(
        int InTargetPID,
        int InWakeUpTID,
        int InInjectionOptions,
        [MarshalAs(UnmanagedType.LPWStr)] string InLibraryPath_x86,
        [MarshalAs(UnmanagedType.LPWStr)] string InLibraryPath_x64,
        IntPtr InPassThruBuffer,
        int InPassThruSize);
    
    public bool InjectHook(int processId, int controllerIndex, string instanceGuid, bool hideOtherControllers)
    {
        if (!IsUserAdmin())
        {
            System.Diagnostics.Debug.WriteLine("[Injection] NOT ADMIN. Injection will fail.");
            return false;
        }
        try
        {
            string hook32 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Nucleus.Hook32.dll");
            string hook64 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Nucleus.Hook64.dll");

            // We pack our settings into a simple byte array (PassThruBuffer)
            // The original Nucleus Hook expects: [ControllerIndex (4 bytes), HideOther (4 bytes)]
            // NEW HANDSHAKE: 
            // We pack the Index (4 bytes) AND the Guid (as a string or specific bytes)
            // Note: The Hook DLL must be compiled to expect this specific buffer layout.
            byte[] guidBytes = System.Text.Encoding.Unicode.GetBytes(instanceGuid.PadRight(40, '\0'));
            byte[] passThru = new byte[4 + 4 + guidBytes.Length];
        
            BitConverter.GetBytes(controllerIndex).CopyTo(passThru, 0);
            BitConverter.GetBytes(hideOtherControllers ? 1 : 0).CopyTo(passThru, 4);
            guidBytes.CopyTo(passThru, 8);

            unsafe
            {
                fixed (byte* pBuffer = passThru)
                {
                    int result = RhInjectLibrary(processId, 0, 0, hook32, hook64, (IntPtr)pBuffer, passThru.Length);
                    return result == 0;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Injection] Critical Failure: {ex.Message}");
            return false;
        }
    }
    
    private bool IsUserAdmin()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }
}