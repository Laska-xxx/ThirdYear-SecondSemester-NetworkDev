using Feature.GameFlow;
using Feature.Session;
using Mirror;
using UnityEngine;

namespace Feature.Network
{
    public class CustomNetworkManager : NetworkManager
    {
        public override void OnServerAddPlayer(NetworkConnectionToClient conn)
        {
            GameObject playerObject = Instantiate(playerPrefab);
            NetworkServer.AddPlayerForConnection(conn, playerObject);

            if (playerObject.TryGetComponent(out PlayerSession session))
                MatchManager.Instance?.RegisterSession(session);
        }

        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            if (conn.identity != null)
            {
                var session = conn.identity.GetComponent<PlayerSession>();

                if (session != null)
                {
                    MatchManager.Instance?.HandlePlayerDisconnected(session);
                    MatchManager.Instance?.UnregisterSession(session);
                }
            }

            base.OnServerDisconnect(conn);
        }

        public override void OnClientDisconnect()
        {
            base.OnClientDisconnect();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
