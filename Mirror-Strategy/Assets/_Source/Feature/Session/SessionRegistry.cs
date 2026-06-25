using System;
using System.Collections.Generic;
using Feature.Units;

namespace Feature.Session
{
    public class SessionRegistry
    {
        private List<PlayerSession> _sessions = new List<PlayerSession>();

        public event Action AllPlayersJoined;

        public IReadOnlyList<PlayerSession> Sessions => _sessions.AsReadOnly();

        public bool TryRegister(PlayerSession session, out Team assignedTeam)
        {
            assignedTeam = Team.None;

            if (_sessions.Contains(session))
                return false;

            _sessions.Add(session);
            assignedTeam = _sessions.Count == 1 ? Team.PinkPlayer : Team.BluePlayer;

            if (_sessions.Count == 2)
                AllPlayersJoined?.Invoke();

            return true;
        }

        public void Unregister(PlayerSession session)
        {
            _sessions.Remove(session);
        }

        public Team GetOpponentOf(Team team)
        {
            return team == Team.PinkPlayer ? Team.BluePlayer : Team.PinkPlayer;
        }
    }
}
