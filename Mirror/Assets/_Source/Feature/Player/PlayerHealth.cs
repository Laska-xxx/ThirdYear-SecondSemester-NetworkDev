using Feature.UI;
using Mirror;
using System;
using UnityEngine;

namespace Feature.Player
{
    public class PlayerHealth : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnHealthChanged))] public int _curHealth;
        [SerializeField] private int maxHealth;

        private PauseMenuUI _pauseMenuUI;
        public int MaxHealth => maxHealth;
        public int CurHealth => _curHealth;

        public event Action<int, int> HealthChanged;

        public void Init(PauseMenuUI pauseMenuUI)
        {
            _pauseMenuUI = pauseMenuUI;
        }

        public override void OnStartClient()
        {
            base.OnStartClient();

            _curHealth = maxHealth;
            HealthChanged?.Invoke(_curHealth, maxHealth);
        }

        [Server]
        public void TakeDamage(int amount)
        {
            if (_curHealth <= 0) 
                return;

            _curHealth = Mathf.Max(_curHealth - amount, 0);

            if (_curHealth <= 0)
            {
                RpcOnDeath();
                Invoke(nameof(Despawn), 0.2f);
            }
        }

        [ClientRpc]
        private void RpcOnDeath()
        {
            if (netIdentity == null)
                return;

            if (isLocalPlayer && _pauseMenuUI != null)
            {
                _pauseMenuUI.PauseOnDeath();
            }
        }

        private void Despawn()
        {
            NetworkServer.Destroy(gameObject);
        }

        private void OnHealthChanged(int oldValue, int newValue)
        {
            HealthChanged?.Invoke(newValue, maxHealth);
        }
    }
}