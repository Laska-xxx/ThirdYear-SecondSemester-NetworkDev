using Core;
using Mirror;
using UnityEngine;
using UnityEngine.UI;

namespace Feature.UI
{
    public class PauseMenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button disconnectButton;

        private InputListener _input;
        private bool _isPaused;

        public void Init(InputListener input)
        {
            _input = input;
            _input.OnEscPressed += TogglePause;
        }

        private void Start()
        {
            disconnectButton.onClick.AddListener(Disconnect);
            pausePanel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_input != null) 
                _input.OnEscPressed -= TogglePause;
        }

        private void TogglePause()
        {
            _isPaused = !_isPaused;
            pausePanel.SetActive(_isPaused);
            Cursor.lockState = _isPaused ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = _isPaused;
        }

        private void Disconnect()
        {
            if (NetworkServer.active && NetworkClient.isConnected)
            {
                NetworkManager.singleton.StopHost();
            }
            else if (NetworkClient.isConnected)
            {
                NetworkManager.singleton.StopClient();
            }
        }
    }
}