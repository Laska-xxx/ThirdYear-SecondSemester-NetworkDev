using Mirror;
using UnityEngine;
using UnityEngine.UI;

namespace Feature.Player
{
    public class PlayerHealthUI : NetworkBehaviour
    {
        [SerializeField] private Slider gameHealthSlider;
        [SerializeField] private Slider hudHealthSlider;

        private PlayerHealth _health;

        public void Init(PlayerHealth health)
        {
            _health = health;
            _health.HealthChanged += UpdateUI;

            UpdateUI(_health.CurHealth, _health.MaxHealth);
        }

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();

            if (hudHealthSlider != null)
            {
                hudHealthSlider.gameObject.SetActive(true);
            }
        }

        private void OnDisable()
        {
            _health.HealthChanged -= UpdateUI;
        }

        private void UpdateUI(int current, int max)
        {
            float ratio = (float)current / max;

            gameHealthSlider.value = ratio;
            hudHealthSlider.value = ratio;
        }
    }
}