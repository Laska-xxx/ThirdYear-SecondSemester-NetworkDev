using Feature.Teams;
using Mirror;
using UnityEngine;

namespace Feature.Player
{
    public class PlayerTeam : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnTeamChanged))] private Team _currentTeam = Team.None;

        [SerializeField] private Renderer[] playerRenderers;
        [SerializeField] private Material pinkMaterial;
        [SerializeField] private Material blueMaterial;

        public Team CurrentTeam => _currentTeam;

        [Server]
        public void Init(Team team)
        {
            _currentTeam = team;
        }

        private void OnTeamChanged(Team oldTeam, Team newTeam)
        {
            if (playerRenderers == null) 
                return;

            var material = newTeam == Team.Pink ? pinkMaterial : blueMaterial;

            foreach (var playerRenderer in playerRenderers)
            {
                playerRenderer.material = material;
            }
        }
    }
}