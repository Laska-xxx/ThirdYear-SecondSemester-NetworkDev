using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Feature.GameFlow;
using Feature.Input;
using Feature.Session;
using Feature.Units;

namespace Feature.UI
{
    public class GameUI : MonoBehaviour
    {
        [SerializeField] private MatchManager matchManager;
        [SerializeField] private PlayerInputController inputController;

        [Header("Gameplay panel")]
        [SerializeField] private TMP_Text turnLabel;
        [SerializeField] private Button endTurnButton;

        [Header("GameOver panel")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TMP_Text gameOverLabel;
        [SerializeField] private Button disconnectButton;
        private MatchManager _matchManager;

        private void OnEnable()
        {
            matchManager.TurnChanged += OnTurnChanged;
            matchManager.MatchEnded += OnMatchEnded;
            endTurnButton.onClick.AddListener(OnEndTurnClicked);
            disconnectButton?.onClick.AddListener(OnDisconnectClicked);

            gameOverPanel.SetActive(false);
            UpdateTurnLabel(matchManager.CurrentTurn);
        }

        private void OnDisable()
        {
            matchManager.TurnChanged -= OnTurnChanged;
            matchManager.MatchEnded -= OnMatchEnded;
            endTurnButton.onClick.RemoveListener(OnEndTurnClicked);
            disconnectButton?.onClick.RemoveListener(OnDisconnectClicked);
        }

        private void OnTurnChanged(Team newTurn)
        {
            UpdateTurnLabel(newTurn);
        }

        private void OnEndTurnClicked()
        {
            if (NetworkClient.connection?.identity != null && NetworkClient.connection.identity.TryGetComponent(out PlayerSession session))
            {
                session.CmdEndTurn();
            }

            inputController.ClearSelection();
        }

        private void OnDisconnectClicked()
        {
            if (NetworkServer.active)
                NetworkManager.singleton.StopHost();
            else if (NetworkClient.isConnected)
                NetworkManager.singleton.StopClient();
        }

        private void OnMatchEnded(Team winner)
        {
            gameOverPanel.SetActive(true);
            gameOverLabel.text = $"Winner — {TeamLabel(winner)}!";
            endTurnButton.interactable = false;
        }

        private void UpdateTurnLabel(Team team)
        {
            if (team == Team.None)
            {
                turnLabel.text = "Waiting second player...";
            }
            else
            {
                turnLabel.text = $"Turn: {TeamLabel(team)}";
            }
        }

        private static string TeamLabel(Team team)
        {
            switch (team)
            {
                case Team.PinkPlayer:
                    return "Pink Player";
                case Team.BluePlayer:
                    return "Blue Player";
                default:
                    return "Draw";
            }
        }
    }
}
