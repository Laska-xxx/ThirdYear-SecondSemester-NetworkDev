using System;
using Feature.Grid;
using Feature.Session;
using Mirror;
using UnityEngine;

namespace Feature.Units
{
    public class UnitSpawner
    {
        private UnitController _unitPrefab;

        public event Action<UnitController> UnitSpawned;

        public UnitSpawner(UnitController unitPrefab)
        {
            _unitPrefab = unitPrefab;
        }

        public void SpawnUnitsForTeam(Team team, GridCoord[] coords, PlayerSession session)
        {
            foreach (var coord in coords)
            {
                UnitController unit = UnityEngine.Object.Instantiate(_unitPrefab);
                unit.Init(team, coord);
                NetworkServer.Spawn(unit.gameObject);

                session.RegisterUnit(unit);
                UnitSpawned?.Invoke(unit);
            }
        }
    }
}
