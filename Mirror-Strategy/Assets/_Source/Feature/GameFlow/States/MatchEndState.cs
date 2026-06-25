using Feature.Units;
using Mirror;

namespace Feature.GameFlow.States
{
    public class MatchEndState : IGameState
    {
        private IMatchContext _context;
        private Team _winner;

        private float _waitBeforeStop = 5f;
        private float _timer;

        public MatchEndState(IMatchContext context, Team winner)
        {
            _context = context;
            _winner = winner;
        }

        public void Enter()
        {
            _context.EndMatch(_winner);
        }

        public void Exit()  { }

        public void Tick(float deltaTime)
        {
            _timer += deltaTime;

            if (_timer >= _waitBeforeStop && NetworkServer.active)
                NetworkManager.singleton.StopHost();
        }
    }
}
