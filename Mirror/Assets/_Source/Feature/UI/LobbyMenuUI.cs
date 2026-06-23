using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Feature.UI
{
    public class LobbyMenuUI : MonoBehaviour
    {
        public static LobbyMenuUI Instance { get; private set; }

        [SerializeField] private GameObject lobbyPanel;
        [SerializeField] private TMP_InputField ipInput;
        [SerializeField] private Button hostButton;
        [SerializeField] private Button clientButton;

        private void Awake()
        {
            Instance = this;

            hostButton.onClick.AddListener(OnHost);
            clientButton.onClick.AddListener(OnClient);

            ShowMenu();
        }

        private void OnHost()
        {
            NetworkManager.singleton.StartHost();
            lobbyPanel.SetActive(false);
        }

        private void OnClient()
        {
            if (ipInput != null && !string.IsNullOrEmpty(ipInput.text))
            {
                NetworkManager.singleton.networkAddress = ipInput.text;
            }
            else
            {
                NetworkManager.singleton.networkAddress = "localhost";
            }

            NetworkManager.singleton.StartClient();
            lobbyPanel.SetActive(false);
        }

        public void ShowMenu()
        {
            lobbyPanel.SetActive(true);
        }
    }
}