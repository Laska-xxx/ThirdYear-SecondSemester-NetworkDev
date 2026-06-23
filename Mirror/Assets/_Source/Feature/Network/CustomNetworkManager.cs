using Feature.UI;
using Mirror;
using UnityEngine;

namespace Feature.Network
{
    public class CustomNetworkManager : NetworkManager
    {
        public override void OnClientDisconnect()
        {
            base.OnClientDisconnect();

            if (LobbyMenuUI.Instance != null)
            {
                LobbyMenuUI.Instance.ShowMenu();
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (PauseMenuUI.Instance != null)
            {
                Destroy(PauseMenuUI.Instance.gameObject);
            }
        }
    }
}