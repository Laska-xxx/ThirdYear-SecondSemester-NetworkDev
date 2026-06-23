using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Feature.UI
{
    public class LobbyMenuUI : MonoBehaviour
    {
        [SerializeField] private TMP_InputField ipInput;
        [SerializeField] private Button hostButton;
        [SerializeField] private Button clientButton;

        private void Awake()
        {
            hostButton.onClick.AddListener(OnHost);
            clientButton.onClick.AddListener(OnClient);
        }

        private void OnHost()
        {
            NetworkManager.singleton.StartHost();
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
        }
    }
}