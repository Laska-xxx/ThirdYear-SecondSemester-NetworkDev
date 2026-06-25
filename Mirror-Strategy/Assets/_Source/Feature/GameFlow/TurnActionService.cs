using System.Collections.Generic;
using Feature.Grid;
using Feature.Session;
using Feature.Units;

namespace Feature.GameFlow
{
    public class TurnActionService
    {
        private readonly GridSystem _grid;
        private readonly UnitOccupancyService _occupancy;

        public TurnActionService(GridSystem grid, UnitOccupancyService occupancy)
        {
            _grid = grid;
            _occupancy = occupancy;
        }

        public bool TryMove(Team currentTurn, PlayerSession requester, UnitController unit, GridCoord target)
        {
            if (!IsRequestValid(currentTurn, requester, unit)) 
                return false;

            return unit.TryMove(target, _occupancy.GetOccupiedExcluding(unit));
        }

        public bool TryAttack(Team currentTurn, PlayerSession requester, UnitController attacker, UnitController target)
        {
            if (!IsRequestValid(currentTurn, requester, attacker)) 
                return false;

            return attacker.TryAttack(target);
        }

        public List<GridCoord> GetReachableCellsFor(UnitController unit)
        {
            var occupied = _occupancy.GetOccupiedExcluding(unit);
            return _grid.GetReachableCells(unit.Coord, unit.MoveRange, occupied);
        }

        private static bool IsRequestValid(Team currentTurn, PlayerSession requester, UnitController unit)
        {
            return requester.AssignedTeam == currentTurn && unit.Team == currentTurn;
        }
    }
}
