using System;
using System.Collections.Generic;
using Feature.GameFlow.States;
using Feature.Grid;
using Feature.Session;
using Feature.Units;
using Mirror;
using UnityEngine;

namespace Feature.GameFlow
{
    public class MatchManager : NetworkBehaviour, IMatchContext, ISessionProvider
    {
        public static MatchManager Instance { get; private set; }

        [SerializeField] private GridSystem grid;
        [SerializeField] private UnitController unitPrefab;

        [Header("Spawn setup")]
        [SerializeField] private GridCoord[] player1StartCoords =
        {
            new GridCoord(0, 0), new GridCoord(0, 2), new GridCoord(0, 4)
        };
        [SerializeField] private GridCoord[] player2StartCoords =
        {
            new GridCoord(7, 7), new GridCoord(7, 5), new GridCoord(7, 3)
        };

        [SyncVar(hook = nameof(OnCurrentTurnChanged))] public Team CurrentTurn = Team.None;
        [SyncVar(hook = nameof(OnWinnerChanged))] public Team Winner = Team.None;

        Team IMatchContext.CurrentTurn => CurrentTurn;

        private IGameState _currentState;
        private readonly List<UnitController> _serverUnits = new();

        private SessionRegistry _sessionRegistry;
        private UnitSpawner _unitSpawner;
        private TurnActionService _turnActions;

        public event Action<Team> TurnChanged;
        public event Action<Team> MatchEnded;

        private void Awake()
        {
            Instance = this;

            _sessionRegistry = new SessionRegistry();
            _sessionRegistry.AllPlayersJoined += SpawnUnits;

            _unitSpawner = new UnitSpawner(unitPrefab);
            _unitSpawner.UnitSpawned += OnUnitSpawned;

            _turnActions = new TurnActionService(grid, new UnitOccupancyService());
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            ChangeState(new WaitingForPlayersState(this, this));
        }

        private void Update()
        {
            if (!isServer) 
                return;

            _currentState?.Tick(Time.deltaTime);
        }

        [Server]
        public void ChangeState(IGameState newState)
        {
            if (_currentState is MatchEndState) 
                return;

            _currentState?.Exit();
            _currentState = newState;
            _currentState?.Enter();
        }

        [Server]
        public void RegisterSession(PlayerSession session)
        {
            if (!_sessionRegistry.TryRegister(session, out Team assignedTeam)) 
                return;

            session.Init(assignedTeam, $"Player {(int)assignedTeam}", this);
        }

        public void UnregisterSession(PlayerSession session)
        {
            _sessionRegistry.Unregister(session);
        }
            
        [Server]
        public void HandlePlayerDisconnected(PlayerSession disconnectedSession)
        {
            if (Winner != Team.None) 
                return;

            Team winner = _sessionRegistry.GetOpponentOf(disconnectedSession.AssignedTeam);

            if (winner == Team.None) 
                return;

            EndMatch(winner);
        }

        [Server]
        private void SpawnUnits()
        {
            var sessions = _sessionRegistry.Sessions;
            _unitSpawner.SpawnUnitsForTeam(Team.PinkPlayer, player1StartCoords, sessions[0]);
            _unitSpawner.SpawnUnitsForTeam(Team.BluePlayer, player2StartCoords, sessions[1]);
        }

        [Server]
        private void OnUnitSpawned(UnitController unit)
        {
            _serverUnits.Add(unit);
            unit.OnServerDied += OnUnitDied;
        }

        [Server]
        public void HandleMoveRequest(PlayerSession requester, UnitController unit, GridCoord target)
        {
            _turnActions.TryMove(CurrentTurn, requester, unit, target);
        }
            
        [Server]
        public void HandleAttackRequest(PlayerSession requester, UnitController attacker, UnitController target)
        {
            _turnActions.TryAttack(CurrentTurn, requester, attacker, target);
        }
          
        [Server]
        public void HandleEndTurn(PlayerSession requester)
        {
            if (requester.AssignedTeam != CurrentTurn) 
                return;

            if (_currentState is TurnPlayState turnState)
                turnState.OnTurnEnded();
        }

        [Server]
        public void AdvanceTurn()
        {
            Team next = CurrentTurn == Team.PinkPlayer ? Team.BluePlayer : Team.PinkPlayer;

            foreach (var unit in _serverUnits)
            {
                if (unit != null && unit.Team == next)
                    unit.ResetTurnFlag();
            }
                
            CurrentTurn = next;
        }

        [Server]
        public void UpdateTurn(Team team)
        {
            CurrentTurn = team;
        }

        [Server]
        public void EndMatch(Team winner)
        {
            Winner = winner;
        }

        public IReadOnlyList<PlayerSession> GetAllSessions()
        {
            return _sessionRegistry.Sessions;
        }

        public List<GridCoord> GetReachableCellsFor(UnitController unit)
        {
            return _turnActions.GetReachableCellsFor(unit);
        }
            
        [Server]
        private void OnUnitDied(UnitController deadUnit)
        {
            _serverUnits.Remove(deadUnit);
            NetworkServer.Destroy(deadUnit.gameObject);
        }

        private void OnCurrentTurnChanged(Team _, Team newValue)
        {
            TurnChanged?.Invoke(newValue);
        }

        private void OnWinnerChanged(Team _, Team newValue)
        {
            if (newValue != Team.None) 
                MatchEnded?.Invoke(newValue);
        }
    }
}
