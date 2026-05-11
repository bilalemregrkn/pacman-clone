using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CMP.Scripts.AiStates
{
    public class ScatterState : GhostState
    {
        private static readonly HashSet<CellType> Movable = new()
            { CellType.Empty, CellType.Pacman, CellType.JoinGameCell };

        public ScatterState(GhostBlackboard blackboard) : base(blackboard) { }

        public override void OnEnter() { }

        public override void Update()
        {
            if (!GhostBlackboard.Movement.ReachedCell) return;

            var pos = GhostBlackboard.Movement.GridPosition;
            var opposite = GhostBlackboard.Movement.CurrentDirection.Reverse();
            var valid = new List<Direction>();

            foreach (var dir in GameSettings.DirectionsToCheck)
            {
                if (dir == opposite) continue;
                var target = pos + dir.ToVector2Int();
                if (GhostBlackboard.GridData.IsCellMovable(target, Movable))
                    valid.Add(dir);
            }

            if (valid.Count == 0)
            {
                GhostBlackboard.Movement.TryMove(opposite);
                return;
            }

            GhostBlackboard.Movement.TryMove(valid[Random.Range(0, valid.Count)]);
        }
    }
}
