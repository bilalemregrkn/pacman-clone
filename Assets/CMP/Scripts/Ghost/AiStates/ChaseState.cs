using System.Collections.Generic;
using UnityEngine;

namespace CMP.Scripts.AiStates
{
    public class ChaseState : GhostState
    {
        private static readonly HashSet<CellType> Movable = new()
            { CellType.Empty, CellType.Pacman, CellType.JoinGameCell };

        public ChaseState(GhostBlackboard blackboard) : base(blackboard) { }

        public override void OnEnter() { }

        public override void Update()
        {
            if (!GhostBlackboard.Movement.ReachedCell) return;

            var pos = GhostBlackboard.Movement.GridPosition;
            var pacmanPos = Vector2Int.RoundToInt(GhostBlackboard.PacmanTransform.position);
            var opposite = GhostBlackboard.Movement.CurrentDirection.Reverse();

            Direction best = Direction.None;
            int bestDist = int.MaxValue;

            foreach (var dir in GameSettings.DirectionsToCheck)
            {
                if (dir == opposite) continue;
                var target = pos + dir.ToVector2Int();
                if (!GhostBlackboard.GridData.IsCellMovable(target, Movable))
                    continue;

                var dist = Mathf.Abs(target.x - pacmanPos.x) + Mathf.Abs(target.y - pacmanPos.y);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = dir;
                }
            }

            if (best != Direction.None)
                GhostBlackboard.Movement.TryMove(best);
            else
                GhostBlackboard.Movement.TryMove(opposite);
        }
    }
}
