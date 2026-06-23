using Core.State;
using Feature.Teams;

namespace Feature.GameFlow.States
{
    public class MatchEndState : IGameState
    {
        private readonly IMatchContext _context;
        private readonly Team _winner;
        private const float WaitTime = 5f;
        private float _timer;

        public MatchEndState(IMatchContext context, Team winner)
        {
            _context = context;
            _winner = winner;
        }

        public void Enter() => _context.UpdateMessage($"Game over! Winner - {_winner}");
        public void Exit() { }

        public void Tick(float deltaTime)
        {
            _timer += deltaTime;
            if (_timer >= WaitTime)
                _context.EndMatch();
        }
    }
}