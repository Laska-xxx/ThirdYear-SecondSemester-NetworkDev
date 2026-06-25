using System;
using System.Collections.Generic;
using Mirror;
using UnityEngine;
using Feature.Grid;

namespace Feature.Units
{
    public enum Team
    {
        None = 0,
        PinkPlayer = 1,
        BluePlayer = 2
    }

    public class UnitController : NetworkBehaviour
    {
        [SerializeField] private UnitVisual visual;

        [Header("Stats")]
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private int moveRange = 3;
        [SerializeField] private int attackDamage = 25;
        [SerializeField] private int attackRange = 1;

        [SyncVar(hook = nameof(OnHealthChanged))] private int _currentHealth;
        [SyncVar(hook = nameof(OnTeamChanged))] private Team _team;
        [SyncVar(hook = nameof(OnCoordChanged))] private GridCoord _coord;
        [SyncVar(hook = nameof(OnExhaustedChanged))] private bool _hasActedThisTurn;

        public int MoveRange => moveRange;
        public int AttackRange => attackRange;
        public int CurrentHealth => _currentHealth;
        public int MaxHealth => maxHealth;
        public bool IsAlive => _currentHealth > 0;
        public Team Team => _team;
        public GridCoord Coord => _coord;
        public bool HasActedThisTurn => _hasActedThisTurn;

        public event Action<UnitController> HealthChanged;
        public event Action<UnitController> Died;
        public event Action<UnitController> OnServerDied;

        private GridSystem _grid;

        private void Awake()
        {
            if (_grid == null)
                _grid = FindAnyObjectByType<GridSystem>();

            print(_grid);
        }

        public override void OnStartClient()
        {
            base.OnStartClient();

            OnTeamChanged(Team.None, _team);

            OnCoordChanged(_coord, _coord);

            OnHealthChanged(maxHealth, _currentHealth);
            OnExhaustedChanged(false, _hasActedThisTurn);
        }

        [Server]
        public void Init(Team ownerTeam, GridCoord startCoord)
        {
            _team = ownerTeam;
            _coord = startCoord;
            _currentHealth = maxHealth;
            _hasActedThisTurn = false;
        }

        [Server]
        public void ResetTurnFlag()
        {
            _hasActedThisTurn = false;
        }

        [Server]
        public bool TryMove(GridCoord target, ICollection<GridCoord> occupied)
        {
            if (_hasActedThisTurn) 
                return false;

            if (!IsAlive)
                return false;

            if (!_grid.CanMoveTo(_coord, target, moveRange, occupied)) 
                return false;

            _coord = target;
            _hasActedThisTurn = true;
            return true;
        }

        [Server]
        public bool TryAttack(UnitController target)
        {
            if (_hasActedThisTurn)
                return false;

            if (!IsAlive || target == null || !target.IsAlive) 
                return false;

            if (_team == target._team)
                return false;

            if (_coord.ManhattanDistance(target._coord) > attackRange) 
                return false;

            target.ApplyDamage(attackDamage);
            _hasActedThisTurn = true;
            return true;
        }

        [Server]
        public void ApplyDamage(int amount)
        {
            if (!IsAlive) 
                return;

            _currentHealth = Mathf.Max(0, _currentHealth - amount);

            if (_currentHealth <= 0)
            {
                OnServerDied?.Invoke(this);
                RpcDie();
            }
        }

        public void SetSelected(bool selected)
        {
            if (visual != null) 
                visual.SetSelected(selected);
        }

        private void OnHealthChanged(int _, int __)
        {
            HealthChanged?.Invoke(this);
        }

        private void OnTeamChanged(Team _, Team n)
        {
            if (visual != null) visual.ApplyTeamColor(n);
        }

        private void OnCoordChanged(GridCoord _, GridCoord n)
        {
            if (_grid != null) 
                transform.position = _grid.CoordToWorld(n);
        }
        private void OnExhaustedChanged(bool _, bool n)
        {
            if (visual != null) 
                visual.SetExhausted(n);
        }

        [ClientRpc]
        private void RpcDie()
        {
            Died?.Invoke(this);
        }
    }
}
