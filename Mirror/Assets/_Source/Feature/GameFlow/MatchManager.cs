using Core.State;
using Feature.GameFlow.States;
using Feature.Player;
using Feature.Teams;
using Mirror;
using System.Collections.Generic;
using UnityEngine;

namespace Feature.GameFlow
{
    public class MatchManager : NetworkBehaviour, IMatchContext, IPlayerProvider
    {
        public static MatchManager Instance { get; private set; }

        [Header("Match Settings")]
        [SerializeField] private int roundsToWin = 15;

        [SyncVar] public int PinkScore;
        [SyncVar] public int BlueScore;
        [SyncVar] public int CurrentRound = 1;
        [SyncVar] public string GameMessage = "Waiting players...";

        public int RoundsToWin => roundsToWin;
        int IMatchContext.CurrentRound => CurrentRound;
        public PlayerSpawner Spawner { get; private set; }

        private IGameState _currentState;
        private readonly List<PlayerBootstrap> _players = new List<PlayerBootstrap>();

        private void Awake()
        {
            Instance = this;
            Spawner = GetComponent<PlayerSpawner>();
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            ChangeState(new WaitingForPlayersState(this, this));
        }

        private void Update()
        {
            if (!isServer) return;
            _currentState?.Tick(Time.deltaTime);
        }

        [Server]
        public void ChangeState(IGameState newState)
        {
            if (_currentState is MatchEndState) return;

            _currentState?.Exit();
            _currentState = newState;
            _currentState?.Enter();
        }

        [Server]
        public void AddScore(Team team)
        {
            if (team == Team.Pink) PinkScore++;
            else if (team == Team.Blue) BlueScore++;
            CheckMatchWinner();
        }

        [Server]
        public void IncrementRound()
        {
            if (CurrentRound >= roundsToWin)
            {
                CheckMatchWinner();
            }
            else
            {
                CurrentRound++;
            }
        }

        [Server]
        public void UpdateMessage(string message) => GameMessage = message;

        [Server]
        public void EndMatch()
        {
            if (NetworkServer.active)
            {
                NetworkManager.singleton.StopHost();
            }
        }

        public void RegisterPlayer(PlayerBootstrap player) => _players.Add(player);
        public void UnregisterPlayer(PlayerBootstrap player) => _players.Remove(player);
        public IReadOnlyList<PlayerBootstrap> GetAllPlayers() => _players.AsReadOnly();

        [Server]
        private void CheckMatchWinner()
        {
            if (CurrentRound >= roundsToWin)
            {
                if (PinkScore == BlueScore)
                {
                    ChangeState(new MatchEndState(this, Team.None));
                }
                else if (PinkScore > BlueScore)
                {
                    ChangeState(new MatchEndState(this, Team.Pink));
                }
                else
                {
                    ChangeState(new MatchEndState(this, Team.Blue));
                }
            }
        }
    }
}