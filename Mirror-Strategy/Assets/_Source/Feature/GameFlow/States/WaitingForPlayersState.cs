using Feature.Session;

namespace Feature.GameFlow.States
{
    public class WaitingForPlayersState : IGameState
    {
        private IMatchContext _context;
        private ISessionProvider _sessionProvider;

        public WaitingForPlayersState(IMatchContext context, ISessionProvider sessionProvider)
        {
            _context = context;
            _sessionProvider = sessionProvider;
        }

        public void Enter() { }
        public void Exit()  { }

        public void Tick(float _)
        {
            if (_sessionProvider.GetAllSessions().Count >= 2)
                _context.ChangeState(new MatchStartState(_context, _sessionProvider));
        }
    }
}
