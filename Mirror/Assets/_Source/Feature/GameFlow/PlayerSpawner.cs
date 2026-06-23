using Feature.Player;
using Feature.Teams;
using System.Collections.Generic;
using UnityEngine;

namespace Feature.GameFlow
{
    public class PlayerSpawner : MonoBehaviour
    {
        [SerializeField] private Transform[] pinkSpawns;
        [SerializeField] private Transform[] blueSpawns;

        public void RespawnPlayers(IEnumerable<PlayerBootstrap> players)
        {
            foreach (var player in players)
            {
                if (player == null) continue;

                player.Health.Respawn();

                Transform spawnPoint = player.Team.CurrentTeam == Team.Pink
                    ? pinkSpawns[Random.Range(0, pinkSpawns.Length)]
                    : blueSpawns[Random.Range(0, blueSpawns.Length)];

                player.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);

                player.RpcTeleport(spawnPoint.position, spawnPoint.rotation);
            }
        }
    }
}