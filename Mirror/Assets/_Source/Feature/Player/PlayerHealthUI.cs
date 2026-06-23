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

        private void Start()
        {
            if (!isLocalPlayer && hudHealthSlider != null)
            {
                hudHealthSlider.gameObject.SetActive(false);
            }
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
            if (_health != null)
            {
                _health.HealthChanged -= UpdateUI;
            }
        }

        private void UpdateUI(int current, int max)
        {
            float ratio = (float)current / max;

            if (gameHealthSlider != null)
            {
                gameHealthSlider.value = ratio;
            }

            if (hudHealthSlider != null)
            {
                hudHealthSlider.value = ratio;
            }
        }
    }
}