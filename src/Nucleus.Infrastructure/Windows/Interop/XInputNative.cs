using System.Runtime.InteropServices;

namespace Nucleus.Infrastructure.Windows.Interop;

internal static partial class XInputNative
{
    // Nucleus uses "openxinput1_3.dll" to support up to 16 controllers
    private const string XInputDll = "xinput1_4.dll";

    [StructLayout(LayoutKind.Sequential)]
    internal struct XInputState
    {
        public uint PacketNumber;
        public XInputGamepad Gamepad;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct XInputGamepad
    {
        public ushort Buttons;
        public byte LeftTrigger;
        public byte RightTrigger;
        public short LeftThumbX;
        public short LeftThumbY;
        public short RightThumbX;
        public short RightThumbY;
    }

    [LibraryImport(XInputDll, EntryPoint = "XInputGetState")]
    internal static partial uint XInputGetState(uint dwUserIndex, out XInputState pState);
}