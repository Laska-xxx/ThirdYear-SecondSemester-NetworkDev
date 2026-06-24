using Feature.UI;
using System.Collections.Generic;
using UnityEngine;

namespace Feature.Player
{
    public class PlayerHealthView : MonoBehaviour
    {
        [SerializeField] private Canvas worldCanvas;
        [SerializeField] private List<GameObject> healthPoints;

        private PlayerHealth _health;

        public void Init(PlayerHealth health)
        {
            _health = health;
            _health.OnHpChanged += UpdateVisuals;

            if (_health.IsLocal)
            {
                worldCanvas.gameObject.SetActive(false);
                UIManager.Instance.UpdateLocalHud(_health.CurrentHp);
            }
            else
            {
                worldCanvas.gameObject.SetActive(true);
                UpdateVisuals(_health.CurrentHp);
            }
        }

        private void UpdateVisuals(int currentHp)
        {
            if (_health.IsLocal)
            {
                UIManager.Instance.UpdateLocalHud(currentHp);
            }
            else
            {
                for (int i = 0; i < healthPoints.Count; i++)
                {
                    healthPoints[i].SetActive(i < currentHp);
                }
            }
        }

        private void OnDestroy()
        {
            if (_health != null)
            {
                _health.OnHpChanged -= UpdateVisuals;
            }
        }
    }
}