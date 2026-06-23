using Feature.Player;
using System.Collections.Generic;

namespace Feature.GameFlow
{
    public interface IPlayerProvider
    {
        IReadOnlyList<PlayerBootstrap> GetAllPlayers();
    }
}