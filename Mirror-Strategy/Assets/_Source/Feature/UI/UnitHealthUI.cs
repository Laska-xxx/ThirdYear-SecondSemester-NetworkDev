using Feature.Units;
using UnityEngine;
using UnityEngine.UI;

namespace Feature.UI
{
    public class UnitHealthUI : MonoBehaviour
    {
        [SerializeField] private Slider healthSlider;
        [SerializeField] private UnitController unit;

        private void Start()
        {
            if (unit == null)
                unit = GetComponentInParent<UnitController>();

            if (unit != null)
            {
                unit.HealthChanged += OnHealthChanged;
                UpdateHealth(unit.CurrentHealth);
            }
        }

        private void OnDestroy()
        {
            if (unit != null)
                unit.HealthChanged -= OnHealthChanged;
        }

        private void OnHealthChanged(UnitController changedUnit)
        {
            UpdateHealth(changedUnit.CurrentHealth);
        }

        private void UpdateHealth(int currentHealth)
        {
            if (healthSlider == null || unit == null) 
                return;

            healthSlider.maxValue = unit.MaxHealth;
            healthSlider.value = currentHealth;
        }
    }
}
