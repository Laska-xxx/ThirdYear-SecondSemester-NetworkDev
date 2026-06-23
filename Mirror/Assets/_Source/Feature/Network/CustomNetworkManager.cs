using Feature.GameFlow;
using Feature.Player;
using Feature.Teams;
using Mirror;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Feature.Network
{
    public class CustomNetworkManager : NetworkManager
    {
        private readonly Dictionary<NetworkConnectionToClient, Team> _activePlayers = new Dictionary<NetworkConnectionToClient, Team>();

        public override void OnClientDisconnect()
        {
            base.OnClientDisconnect();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public override void OnServerAddPlayer(NetworkConnectionToClient conn)
        {
            Debug.Log($"OnServerAddPlayer called for connection {conn.connectionId}");

            Team assignedTeam = GetBalancedTeam();

            GameObject player = Instantiate(playerPrefab, GetStartPosition().position, Quaternion.identity);
            player.GetComponent<PlayerTeam>().Init(assignedTeam);
            NetworkServer.AddPlayerForConnection(conn, player);

            MatchManager.Instance?.RegisterPlayer(player.GetComponent<PlayerBootstrap>());

            _activePlayers[conn] = assignedTeam;
        }

        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            if (conn.identity != null)
            {
                var player = conn.identity.GetComponent<PlayerBootstrap>();
                if (player != null)
                {
                    MatchManager.Instance?.UnregisterPlayer(player);
                }
            }

            if (_activePlayers.ContainsKey(conn))
            {
                _activePlayers.Remove(conn);
            }

            base.OnServerDisconnect(conn);
        }

        private Team GetBalancedTeam()
        {
            int pinkCount = _activePlayers.Values.Count(t => t == Team.Pink);
            int blueCount = _activePlayers.Values.Count(t => t == Team.Blue);

            return (pinkCount <= blueCount) ? Team.Pink : Team.Blue;
        }
    }
}