using Mirror;
using System;
using UnityEngine;

namespace Feature.Player
{
    public class PlayerHealth : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnHealthChanged))] public int _curHealth;
        [SerializeField] private int maxHealth = 100;
        
        public int MaxHealth => maxHealth;
        public int CurHealth => _curHealth;
        public bool IsDead => _curHealth <= 0;

        public event Action<int, int> HealthChanged;
        public event Action OnDeath;
        public event Action OnRespawn;

        public override void OnStartServer()
        {
            base.OnStartServer();
            Respawn();
        }

        [Server]
        public void TakeDamage(int amount)
        {
            if (_curHealth <= 0) return;

            _curHealth = Mathf.Max(_curHealth - amount, 0);

            if (_curHealth <= 0)
            {
                OnDeath?.Invoke();
                RpcDie();
            }
        }

        [Server]
        public void Respawn()
        {
            _curHealth = maxHealth;
            OnRespawn?.Invoke();
            RpcRespawn();
        }

        [ClientRpc]
        private void RpcDie() { }

        [ClientRpc]
        private void RpcRespawn() { }

        private void OnHealthChanged(int oldValue, int newValue)
        {
            HealthChanged?.Invoke(newValue, maxHealth);
        }
    }
}