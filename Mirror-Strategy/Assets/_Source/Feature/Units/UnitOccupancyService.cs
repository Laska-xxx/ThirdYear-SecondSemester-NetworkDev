using System.Collections.Generic;
using UnityEngine;
using Feature.Grid;

namespace Feature.Units
{
    public class UnitOccupancyService
    {
        public List<GridCoord> GetOccupiedExcluding(UnitController excluded, IEnumerable<UnitController> allUnits = null)
        {
            var source = allUnits ?? Object.FindObjectsByType<UnitController>(FindObjectsInactive.Exclude);

            var list = new List<GridCoord>();

            foreach (var unit in source)
            {
                if (unit == excluded || !unit.IsAlive) 
                    continue;

                list.Add(unit.Coord);
            }

            return list;
        }
    }
}
