using Core;
using Feature.GameFlow;
using Feature.Grid;
using Feature.Session;
using Feature.Units;
using Mirror;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Feature.Input
{
    public class PlayerInputController : MonoBehaviour
    {
        [SerializeField] private GridSystem grid;
        [SerializeField] private MatchManager matchManager;
        [SerializeField] private LayerMask unitLayerMask;
        [SerializeField] private Camera mainCamera;
        [SerializeField] private ReachableCellsHighlighter cellsHighlighter;

        private InputListener _input;
        private UnitController _selectedUnit;
        private PlayerSession _localSession;
        private List<GridCoord> _reachableCells = new();

        public UnitController SelectedUnit => _selectedUnit;
        public event Action<UnitController> SelectionChanged;

        private void Awake()
        {
            if (mainCamera == null)
                mainCamera = Camera.main;

            _input = new InputListener();
            _input.Enable();
        }

        private void OnEnable()
        {
            _input.OnClicked += OnClicked;
        }

        private void OnDisable()
        {
            _input.OnClicked -= OnClicked;
        }

        private void Update()
        {
            if (_localSession == null)
                TryResolveLocalSession();
        }

        private void TryResolveLocalSession()
        {
            if (NetworkClient.localPlayer != null && NetworkClient.localPlayer.TryGetComponent(out _localSession))
                return;

            foreach (var s in FindObjectsByType<PlayerSession>(FindObjectsInactive.Exclude))
            {
                if (s.isLocalPlayer)
                {
                    _localSession = s;
                    return;
                }
            }
        }

        private void OnClicked(Vector2 screenPosition)
        {
            if (_localSession == null)
                return;

            Vector3 worldPoint = mainCamera.ScreenToWorldPoint(screenPosition);
            worldPoint.z = 0f;

            UnitController clickedUnit = FindUnitAtWorldPoint(worldPoint);

            if (clickedUnit != null)
            {
                HandleUnitClick(clickedUnit);
                return;
            }

            if (_selectedUnit != null)
                HandleEmptyCellClick(grid.WorldToCoord(worldPoint));
        }

        private void HandleUnitClick(UnitController clickedUnit)
        {
            if (clickedUnit.Team == _localSession.AssignedTeam)
            {
                SelectUnit(clickedUnit);
                return;
            }

            if (_selectedUnit != null)
                _localSession.CmdRequestAttack(_selectedUnit.netIdentity, clickedUnit.netIdentity);
        }

        private void HandleEmptyCellClick(GridCoord targetCoord)
        {
            if (!_reachableCells.Contains(targetCoord))
                return;

            _localSession.CmdRequestMove(_selectedUnit.netIdentity, targetCoord);
        }

        private void SelectUnit(UnitController unit)
        {
            _selectedUnit?.SetSelected(false);
            _selectedUnit = unit;
            _selectedUnit.SetSelected(true);

            _reachableCells = matchManager.GetReachableCellsFor(unit);

            if (!_reachableCells.Contains(unit.Coord))
                _reachableCells.Add(unit.Coord);

            cellsHighlighter?.ShowCells(_reachableCells);
            SelectionChanged?.Invoke(unit);
        }

        public void ClearSelection()
        {
            _selectedUnit?.SetSelected(false);
            _selectedUnit = null;
            _reachableCells.Clear();
            cellsHighlighter?.HideAll();
            SelectionChanged?.Invoke(null);
        }

        private UnitController FindUnitAtWorldPoint(Vector3 worldPoint)
        {
            Collider2D hit = Physics2D.OverlapPoint(worldPoint, unitLayerMask);

            if (hit == null)
                return null;

            hit.TryGetComponent(out UnitController unit);
            return unit;
        }
    }
}
