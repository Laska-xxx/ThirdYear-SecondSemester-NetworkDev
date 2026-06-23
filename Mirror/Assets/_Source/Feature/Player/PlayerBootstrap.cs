using Core;
using Feature.Bullets;
using Feature.UI;
using Mirror;
using UnityEngine;

namespace Feature.Player
{
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerShooting), typeof(PlayerHealth))]
    public class PlayerBootstrap : NetworkBehaviour
    {
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerViewHandler view;
        [SerializeField] private PlayerShooting shooting;
        [SerializeField] private PlayerHealth health;
        [SerializeField] private PlayerHealthUI healthUI;
        [SerializeField] private PauseMenuUI pauseMenu;
        [SerializeField] private PlayerTeam team;

        [SerializeField] private GameObject visualsRoot;

        public PlayerMovement Movement => movement;
        public PlayerViewHandler View => view;
        public PlayerShooting Shooting => shooting;
        public PlayerHealth Health => health;
        public PlayerTeam Team => team;

        private InputListener _input;

        public override void OnStartServer()
        {
            base.OnStartServer();
            shooting.InitPool(BulletPool.Instance);
            health.OnDeath += () => RpcDisableControl();
            health.OnRespawn += () => RpcEnableControl();
        }

        public override void OnStartClient()
        {
            base.OnStartClient();
            healthUI.Init(health);
        }

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();

            _input = new InputListener();
            _input.Enable();

            movement.Init(_input);
            view.Init(_input);
            shooting.Init(_input, team);
            pauseMenu.Init(_input);
        }

        private void OnDestroy()
        {
            _input?.Dispose();
        }

        [ClientRpc]
        private void RpcDisableControl()
        {
            movement.enabled = false;
            shooting.enabled = false;
            view.enabled = false;

            if (visualsRoot != null) visualsRoot.SetActive(false);
        }

        [ClientRpc]
        private void RpcEnableControl()
        {
            movement.enabled = true;
            shooting.enabled = true;
            view.enabled = true;

            if (visualsRoot != null) visualsRoot.SetActive(true);
        }

        [ClientRpc]
        public void RpcTeleport(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);

            if (TryGetComponent<Rigidbody>(out var rb))
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
    }
}