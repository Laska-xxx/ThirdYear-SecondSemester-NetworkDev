using Network;
using System.Collections.Generic;
using UnityEngine;

namespace Feature.Player
{
    public class PlayerSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private List<Transform> spawnPoints;

        private readonly Dictionary<string, PlayerBootstrapper> _activePlayers = new();

        private void Start()
        {
            NetworkManager.Instance.OnStateReceived += OnNetworkStateUpdated;

            Vector3 startPos = spawnPoints[Random.Range(0, spawnPoints.Count)].position;
            float startRotY = 0f;

            NetworkManager.Instance.JoinGame(startPos.x, startPos.y, startPos.z, startRotY);
        }

        private void OnNetworkStateUpdated(ServerStatePacket state)
        {
            HashSet<string> receivedIds = new();

            foreach (var playerData in state.players)
            {
                receivedIds.Add(playerData.id);

                if (!_activePlayers.ContainsKey(playerData.id))
                {
                    bool isLocal = playerData.id == NetworkManager.Instance.LocalPlayerId;

                    Vector3 serverPos = new Vector3(playerData.x, playerData.y, playerData.z);
                    Quaternion serverRot = Quaternion.Euler(0, playerData.rotY, 0);

                    GameObject pObj = Instantiate(playerPrefab, serverPos, serverRot);
                    PlayerBootstrapper bootstrapper = pObj.GetComponent<PlayerBootstrapper>();

                    bootstrapper.Bootstrap(playerData.id, isLocal);
                    _activePlayers.Add(playerData.id, bootstrapper);
                }
                else
                {
                    PlayerBootstrapper boot = _activePlayers[playerData.id];

                    boot.GetComponent<PlayerMovement>().SetNetworkPosition(new Vector3(playerData.x, playerData.y, playerData.z));
                    boot.GetComponent<PlayerViewHandler>().SetNetworkRotation(playerData.rotY);
                    boot.GetComponent<PlayerHealth>().UpdateStateFromServer(playerData.hp, playerData.isDead);
                }
            }

            List<string> toRemove = new();

            foreach (var pair in _activePlayers)
            {
                if (!receivedIds.Contains(pair.Key)) toRemove.Add(pair.Key);
            }

            foreach (var id in toRemove)
            {
                Destroy(_activePlayers[id].gameObject);
                _activePlayers.Remove(id);
            }
        }

        private void OnDestroy()
        {
            if (NetworkManager.Instance != null)
                NetworkManager.Instance.OnStateReceived -= OnNetworkStateUpdated;
        }
    }
}