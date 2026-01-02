namespace Nucleus.Abstractions.Models;

public class GamepadState
{
    public bool IsConnected { get; set; }
    
    // Simplification of the 100+ properties in the OG GamepadState.cs
    public bool Buttons_A { get; set; }
    public bool Buttons_B { get; set; }
    public bool Buttons_X { get; set; }
    public bool Buttons_Y { get; set; }
    
    public short LeftStickX { get; set; }
    public short LeftStickY { get; set; }

    // This method helps the UI know if ANY action is happening
    // Use a standard 25% deadzone (approx 8000)
    private const int Deadzone = 8000;

    public bool IsInUse => Buttons_A || Buttons_B || Buttons_X || Buttons_Y || 
                           Math.Abs((long)LeftStickX) > Deadzone || 
                           Math.Abs((long)LeftStickY) > Deadzone;
}