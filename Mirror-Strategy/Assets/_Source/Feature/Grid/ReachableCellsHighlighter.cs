using System.Collections.Generic;
using UnityEngine;

namespace Feature.Grid
{
    public class ReachableCellsHighlighter : MonoBehaviour
    {
        [SerializeField] private GridSystem grid;
        [SerializeField] private GameObject cellHighlightPrefab;
        [SerializeField] private int poolSize = 32;

        private List<GameObject> _pool = new();
        private float _highlightScale = 1f;

        private void Awake()
        {
            _highlightScale = CalcScale();

            for (int i = 0; i < poolSize; i++)
                _pool.Add(CreateHighlight());
        }

        public void ShowCells(List<GridCoord> cells)
        {
            HideAll();

            if (cells == null || cells.Count == 0) 
                return;

            while (_pool.Count < cells.Count)
                _pool.Add(CreateHighlight());

            for (int i = 0; i < cells.Count; i++)
            {
                if (!grid.IsInside(cells[i])) 
                    continue;

                GameObject go = _pool[i];
                go.transform.position = grid.CoordToWorld(cells[i]);
                go.transform.localScale = Vector3.one * _highlightScale;
                go.SetActive(true);
            }
        }

        public void HideAll()
        {
            foreach (var go in _pool)
                go.SetActive(false);
        }

        private GameObject CreateHighlight()
        {
            var go = Instantiate(cellHighlightPrefab, transform);
            go.SetActive(false);
            return go;
        }

        private float CalcScale()
        {
            var sr = cellHighlightPrefab.GetComponent<SpriteRenderer>();

            if (sr == null || sr.sprite == null) 
                return 1f;

            float size = sr.sprite.bounds.size.x;
            return size > 0f ? grid.CellSize / size : 1f;
        }
    }
}
