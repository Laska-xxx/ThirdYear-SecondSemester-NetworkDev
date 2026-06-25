using UnityEngine;

namespace Feature.Units
{
    public class UnitVisual : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private SpriteRenderer selectionRingRenderer;

        [SerializeField] private Color pinkPlayerColor;
        [SerializeField] private Color bluePlayerColor;
        [SerializeField] private Color exhaustedTint;

        private Color _baseColor;

        private void Awake()
        {
            if (bodyRenderer == null)
                bodyRenderer = GetComponent<SpriteRenderer>();

            if (selectionRingRenderer != null)
                selectionRingRenderer.enabled = false;
        }

        public void ApplyTeamColor(Team team)
        {
            _baseColor = team == Team.PinkPlayer ? pinkPlayerColor : bluePlayerColor;
            bodyRenderer.color = _baseColor;
        }

        public void SetSelected(bool selected)
        {
            if (selectionRingRenderer != null)
                selectionRingRenderer.enabled = selected;
        }

        public void SetExhausted(bool exhausted)
        {
            bodyRenderer.color = exhausted ? Color.Lerp(_baseColor, exhaustedTint, 0.6f) : _baseColor;
        }
    }
}
