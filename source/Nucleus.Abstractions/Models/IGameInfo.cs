namespace Nucleus.Abstractions.Models;

public interface IGameInfo
{
    string GameName { get; }
    string ExePath { get; }
    string IconPath { get; }
    string HandlerId { get; } // Links to the JS handler
}