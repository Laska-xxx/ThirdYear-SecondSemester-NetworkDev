using Feature.GameFlow;
using TMPro;
using UnityEngine;

namespace Feature.Player
{
    public class GameInfoUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI infoText;
        [SerializeField] private TextMeshProUGUI roundText;

        private void Update()
        {
            if (MatchManager.Instance == null) return;

            scoreText.text = $"Pink: {MatchManager.Instance.PinkScore} - Blue: {MatchManager.Instance.BlueScore}";
            roundText.text = $"Round {MatchManager.Instance.CurrentRound}";

            infoText.text = MatchManager.Instance.GameMessage;
            infoText.gameObject.SetActive(!string.IsNullOrEmpty(MatchManager.Instance.GameMessage));
        }

    }
}