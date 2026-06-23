using Core.State;
using Feature.Teams;
using System.Linq;

namespace Feature.GameFlow.States
{
    public class RoundPlayState : IGameState
    {
        private readonly IMatchContext _context;
        private readonly IPlayerProvider _playerProvider;
        private const float CheckInterval = 0.5f;
        private float _checkTimer;

        public RoundPlayState(IMatchContext context, IPlayerProvider playerProvider)
        {
            _context = context;
            _playerProvider = playerProvider;
        }

        public void Enter() { }
        public void Exit() { }

        public void Tick(float deltaTime)
        {
            _checkTimer += deltaTime;
            if (_checkTimer >= CheckInterval)
            {
                _checkTimer = 0f;
                CheckWinCondition();
            }
        }

        private void CheckWinCondition()
        {
            var players = _playerProvider.GetAllPlayers();
            if (players.Count == 0) return;

            bool pinkAlive = players.Any(p => p.Health.CurHealth > 0 && p.Team.CurrentTeam == Team.Pink);
            bool blueAlive = players.Any(p => p.Health.CurHealth > 0 && p.Team.CurrentTeam == Team.Blue);

            if (!pinkAlive && blueAlive)
                ResolveRound(Team.Blue, "Blue wins the round!");
            else if (!blueAlive && pinkAlive)
                ResolveRound(Team.Pink, "Pink wins the round!");
            else if (!pinkAlive && !blueAlive)
                ResolveRound(Team.None, "Draw!");
        }

        private void ResolveRound(Team winner, string message)
        {
            _context.UpdateMessage(message);
            if (winner != Team.None)
                _context.AddScore(winner);
            _context.ChangeState(new RoundEndState(_context, _playerProvider));
        }
    }
}