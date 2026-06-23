using Core.State;
using System.Linq;

namespace Feature.GameFlow.States
{
    public class WaitingForPlayersState : IGameState
    {
        private readonly IMatchContext _context;
        private readonly IPlayerProvider _playerProvider;

        public WaitingForPlayersState(IMatchContext context, IPlayerProvider playerProvider)
        {
            _context = context;
            _playerProvider = playerProvider;
        }

        public void Enter() => _context.UpdateMessage("Waiting for players...");
        public void Exit() { }

        public void Tick(float deltaTime)
        {
            if (_playerProvider.GetAllPlayers().Count(p => p != null) >= 2)
            {
                _context.ChangeState(new RoundStartState(_context, _playerProvider));
            }
        }
    }
}