using System;
using UnityEngine;

namespace Feature.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        public event Action<int> OnHpChanged;
        public event Action OnDeath;
        public event Action OnRespawn;

        public string PlayerId { get; private set; }
        public bool IsLocal { get; private set; }
        public int CurrentHp { get; private set; } = 3;
        public bool IsDead { get; private set; }

        public void Init(string id, bool isLocal)
        {
            PlayerId = id;
            IsLocal = isLocal;
        }

        public void UpdateStateFromServer(int hp, bool isDead)
        {
            if (CurrentHp != hp)
            {
                CurrentHp = hp;
                OnHpChanged?.Invoke(CurrentHp);
            }

            if (IsDead != isDead)
            {
                IsDead = isDead;
                if (IsDead) OnDeath?.Invoke();
                else OnRespawn?.Invoke();
            }
        }
    }
}