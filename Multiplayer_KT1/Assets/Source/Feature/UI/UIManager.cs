using Network;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Feature.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [SerializeField] private List<GameObject> healthPoints;

        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Button restartButton;

        private void Awake()
        {
            if (Instance == null) 
                Instance = this;
            else 
                Destroy(gameObject);

            gameOverPanel.SetActive(false);
            restartButton.onClick.AddListener(OnRestartClicked);
        }

        public void UpdateLocalHud(int currentHp)
        {
            for (int i = 0; i < healthPoints.Count; i++)
            {
                healthPoints[i].SetActive(i < currentHp);
            }
        }

        public void ShowGameOverScreen(bool show)
        {
            gameOverPanel.SetActive(show);
        }

        private void OnRestartClicked()
        {
            ClientActionPacket restartPacket = new()
            {
                type = "restart",
                id = NetworkManager.Instance.LocalPlayerId
            };
            NetworkManager.Instance.SendPacket(restartPacket);
        }
    }
}