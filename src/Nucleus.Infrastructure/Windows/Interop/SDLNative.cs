using System.Runtime.InteropServices;

namespace Nucleus.Infrastructure.Windows.Interop;

internal static partial class SDLNative
{
    private const string SDLDll = "SDL2.dll";

    [LibraryImport(SDLDll, EntryPoint = "SDL_Init")]
    internal static partial int SDL_Init(uint flags);

    [LibraryImport(SDLDll, EntryPoint = "SDL_NumJoysticks")]
    internal static partial int SDL_NumJoysticks();

    [LibraryImport(SDLDll, EntryPoint = "SDL_JoystickNameForIndex")]
    internal static partial IntPtr SDL_JoystickNameForIndex(int deviceIndex);
    
    // NEW: Used to get the unique GUID for the joystick
    [LibraryImport(SDLDll, EntryPoint = "SDL_JoystickGetDeviceGUID")]
    internal static partial Guid SDL_JoystickGetDeviceGUID(int deviceIndex);
    
    // Add these to SdlNative.cs
    [LibraryImport(SDLDll, EntryPoint = "SDL_JoystickOpen")]
    internal static partial IntPtr SDL_JoystickOpen(int deviceIndex);
    
    [LibraryImport(SDLDll, EntryPoint = "SDL_JoystickClose")]
    internal static partial IntPtr SDL_JoystickClose(nint deviceIndex);

    [LibraryImport(SDLDll, EntryPoint = "SDL_JoystickGetButton")]
    internal static partial byte SDL_JoystickGetButton(IntPtr joystick, int button);

    [LibraryImport(SDLDll, EntryPoint = "SDL_JoystickGetAxis")]
    internal static partial short SDL_JoystickGetAxis(IntPtr joystick, int axis);
    
    [LibraryImport(SDLDll, EntryPoint = "SDL_PumpEvents")]
    internal static partial void SDL_PumpEvents();
    
    [LibraryImport(SDLDll, EntryPoint = "SDL_JoystickPathForIndex")]
    internal static partial IntPtr SDL_JoystickPathForIndex(int deviceIndex);
}