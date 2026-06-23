using Core.State;
using Feature.Teams;

namespace Feature.GameFlow
{
    public interface IMatchContext
    {
        int RoundsToWin { get; }
        int CurrentRound { get; }
        PlayerSpawner Spawner { get; }

        void AddScore(Team team);
        void IncrementRound();
        void UpdateMessage(string message);
        void ChangeState(IGameState state);
        void EndMatch();
    }
}
