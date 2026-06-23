using Core.State;

namespace Feature.GameFlow.States
{
    public class RoundEndState : IGameState
    {
        private readonly IMatchContext _context;
        private readonly IPlayerProvider _playerProvider;
        private const float WaitTime = 4f;
        private float _timer;

        public RoundEndState(IMatchContext context, IPlayerProvider playerProvider)
        {
            _context = context;
            _playerProvider = playerProvider;
        }

        public void Enter() { }
        public void Exit() { }

        public void Tick(float deltaTime)
        {
            _timer += deltaTime;
            if (_timer >= WaitTime)
            {
                _context.IncrementRound();
                _context.ChangeState(new RoundStartState(_context, _playerProvider));
            }
        }
    }
}