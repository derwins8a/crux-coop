using Nucleus.Abstractions.Models;

namespace Nucleus.Abstractions.Interfaces;

public interface IGameManager
{
    Task Play(GameProfile profile, IEnumerable<IUserDevice> players);
}