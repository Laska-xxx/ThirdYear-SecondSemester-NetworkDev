using Feature.UI;
using System.Collections.Generic;
using UnityEngine;

namespace Feature.Player
{
    public class PlayerLifeController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private List<GameObject> playerVisual;
        [SerializeField] private Collider playerCollider;

        private PlayerHealth _health;

        public void Init(PlayerHealth health)
        {
            _health = health;
            _health.OnDeath += HandleDeath;
            _health.OnRespawn += HandleRespawn;
        }

        private void HandleDeath()
        {
            if (_health.IsLocal)
            {
                UIManager.Instance.ShowGameOverScreen(true);
                Cursor.lockState = CursorLockMode.None;
            }

            if (playerCollider != null)
            {
                playerCollider.enabled = false;
            }

            foreach (var obj in playerVisual)
            {
                obj.SetActive(false);
            }
        }

        private void HandleRespawn()
        {
            if (_health.IsLocal)
            {
                UIManager.Instance.ShowGameOverScreen(false);
                Cursor.lockState = CursorLockMode.Locked;
            }

            if (playerCollider != null)
            {
                playerCollider.enabled = true;
            }

            foreach (var obj in playerVisual)
            {
                obj.SetActive(true);
            }
        }

        private void OnDestroy()
        {
            if (_health != null)
            {
                _health.OnDeath -= HandleDeath;
                _health.OnRespawn -= HandleRespawn;
            }
        }
    }
}