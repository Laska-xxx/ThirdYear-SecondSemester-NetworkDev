using System.Collections.Generic;
using Mirror;
using Feature.Grid;
using Feature.Units;
using Feature.GameFlow;

namespace Feature.Session
{
    public class PlayerSession : NetworkBehaviour
    {
        [SyncVar] private Team _assignedTeam;
        [SyncVar] private string _playerDisplayName;

        public Team AssignedTeam => _assignedTeam;
        public string PlayerDisplayName => _playerDisplayName;

        private MatchManager _matchManager;
        private readonly List<UnitController> _units = new();

        public IReadOnlyList<UnitController> Units => _units.AsReadOnly();

        [Server]
        public void Init(Team team, string displayName, MatchManager matchManager)
        {
            _assignedTeam = team;
            _playerDisplayName = displayName;
            _matchManager = matchManager;
        }

        public override void OnStartServer()
        {
            base.OnStartServer();

            if (_assignedTeam == Team.None)
                MatchManager.Instance?.RegisterSession(this);

            _matchManager ??= MatchManager.Instance;
        }

        public void RegisterUnit(UnitController unit)
        {
            _units.Add(unit);
        }

        public void UnregisterUnit(UnitController unit)
        {
            _units.Remove(unit);
        }


        [Command]
        public void CmdRequestMove(NetworkIdentity unitIdentity, GridCoord target)
        {
            ResolveMatchManager();

            if (_matchManager == null)
                return;

            if (!ValidateOwnership(unitIdentity, out UnitController unit))
                return;

            _matchManager.HandleMoveRequest(this, unit, target);
        }

        [Command]
        public void CmdRequestAttack(NetworkIdentity attackerIdentity, NetworkIdentity targetIdentity)
        {
            ResolveMatchManager();

            if (_matchManager == null)
                return;

            if (!ValidateOwnership(attackerIdentity, out UnitController attacker))
                return;

            if (targetIdentity == null || !targetIdentity.TryGetComponent(out UnitController target))
                return;

            _matchManager.HandleAttackRequest(this, attacker, target);
        }

        [Command]
        public void CmdEndTurn()
        {
            ResolveMatchManager();
            _matchManager?.HandleEndTurn(this);
        }
        private void ResolveMatchManager()
        {
            _matchManager ??= MatchManager.Instance;
        }

        [Server]
        private bool ValidateOwnership(NetworkIdentity identity, out UnitController unit)
        {
            unit = null;
            if (identity == null)
                return false;

            if (!identity.TryGetComponent(out UnitController ctrl))
                return false;

            if (ctrl.Team != _assignedTeam)
                return false;

            unit = ctrl;
            return true;
        }
    }
}
