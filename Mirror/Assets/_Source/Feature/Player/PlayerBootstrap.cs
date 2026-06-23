using Core;
using Feature.Bullets;
using Feature.UI;
using Mirror;
using UnityEngine;
using UnityEngine.Windows;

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

        private InputListener _input;
        private BulletPool _bulletPool;

        public override void OnStartServer()
        {
            base.OnStartServer();

            BulletPool bulletPool = BulletPool.Instance;
            shooting.InitPool(bulletPool);
        }

        public override void OnStartClient()
        {
            base.OnStartClient();

            if (healthUI != null)
            {
                healthUI.Init(health);
            }
        }

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();

            _input = new InputListener();
            _input.Enable();

            movement.Init(_input);
            shooting.InitInput(_input);
            view.Init(_input);
            health.Init(pauseMenu);
            pauseMenu.Init(_input);
        }

        private void OnDestroy()
        {
            _input?.Dispose();
        }
    }
}