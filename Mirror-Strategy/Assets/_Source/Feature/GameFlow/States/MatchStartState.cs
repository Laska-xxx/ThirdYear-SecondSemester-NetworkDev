using Feature.Session;
using Feature.Units;

namespace Feature.GameFlow.States
{
    public class MatchStartState : IGameState
    {
        private IMatchContext _context;
        private ISessionProvider _sessionProvider;

        private float _startDelay = 1f;
        private float _timer;

        public MatchStartState(IMatchContext context, ISessionProvider sessionProvider)
        {
            _context = context;
            _sessionProvider = sessionProvider;
        }

        public void Enter()
        {
            _context.UpdateTurn(Team.PinkPlayer);
        }

        public void Exit()  { }

        public void Tick(float deltaTime)
        {
            _timer += deltaTime;

            if (_timer >= _startDelay)
                _context.ChangeState(new TurnPlayState(_context, _sessionProvider));
        }
    }
}
