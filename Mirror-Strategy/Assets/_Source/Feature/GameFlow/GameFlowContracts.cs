using Feature.Units;

namespace Feature.GameFlow
{
    public interface IGameState
    {
        void Enter();
        void Exit();
        void Tick(float deltaTime);
    }

    public interface IMatchContext
    {
        Team CurrentTurn { get; }

        void ChangeState(IGameState state);
        void AdvanceTurn();
        void EndMatch(Team winner);
        void UpdateTurn(Team team);
    }
}
