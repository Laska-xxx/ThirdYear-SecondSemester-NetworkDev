using System.Linq;
using Feature.Session;
using Feature.Units;

namespace Feature.GameFlow.States
{
    public class TurnPlayState : IGameState
    {
        private IMatchContext _context;
        private ISessionProvider _sessionProvider;

        public TurnPlayState(IMatchContext context, ISessionProvider sessionProvider)
        {
            _context = context;
            _sessionProvider = sessionProvider;
        }

        public void Enter() { }
        public void Exit()  { }
        public void Tick(float _) { }

        public void OnTurnEnded()
        {
            if (!CheckVictoryCondition())
                _context.AdvanceTurn();
        }

        private bool CheckVictoryCondition()
        {
            var sessions = _sessionProvider.GetAllSessions();

            bool p1Alive = sessions.Any(s => s != null && s.Units.Any(u => u.IsAlive && u.Team == Team.PinkPlayer));
            bool p2Alive = sessions.Any(s => s != null && s.Units.Any(u => u.IsAlive && u.Team == Team.BluePlayer));

            if (p1Alive && p2Alive) 
                return false;

            Team winner = p1Alive ? Team.PinkPlayer : Team.BluePlayer;
            _context.ChangeState(new MatchEndState(_context, winner));
            return true;
        }
    }
}
