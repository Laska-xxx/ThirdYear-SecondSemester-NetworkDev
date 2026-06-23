using Core.State;

namespace Feature.GameFlow.States
{
    public class RoundStartState : IGameState
    {
        private readonly IMatchContext _context;
        private readonly IPlayerProvider _playerProvider;
        private const float WaitTime = 3f;
        private float _timer;

        public RoundStartState(IMatchContext context, IPlayerProvider playerProvider)
        {
            _context = context;
            _playerProvider = playerProvider;
        }

        public void Enter()
        {
            _context.UpdateMessage($"Round {_context.CurrentRound} starting...");
            _context.Spawner.RespawnPlayers(_playerProvider.GetAllPlayers());
        }

        public void Exit() => _context.UpdateMessage("");

        public void Tick(float deltaTime)
        {
            _timer += deltaTime;
            if (_timer >= WaitTime)
                _context.ChangeState(new RoundPlayState(_context, _playerProvider));
        }
    }
}