using UnityEngine;

namespace CMP.Scripts.AiStates
{
    // Moves the ghost from its spawn zone up through the gate to the JoinGameCell.
    public class JoiningGameState : GhostState
    {
        private Vector2Int _targetCell;
        private bool _exitedHouse;

        public JoiningGameState(GhostBlackboard blackboard) : base(blackboard) { }

        public override void OnEnter()
        {
            var joinCells = GhostBlackboard.GridData.GetCoordsOfCellType(CellType.JoinGameCell);
            _targetCell = joinCells[0];
            _exitedHouse = false;
        }

        public override void Update()
        {
            if (!GhostBlackboard.Movement.ReachedCell) return;

            var pos = GhostBlackboard.Movement.GridPosition;

            if (pos == _targetCell)
            {
                GhostBlackboard.CurrentState = new ScatterState(GhostBlackboard);
                GhostBlackboard.CurrentState.OnEnter();
                return;
            }

            // Move toward the join cell; allow passing through the gate while exiting
            var delta = _targetCell - pos;
            var preferred = delta.y != 0
                ? (delta.y > 0 ? Direction.Up : Direction.Down)
                : (delta.x > 0 ? Direction.Right : Direction.Left);

            if (!GhostBlackboard.Movement.TryMove(preferred, canUseGate: true))
            {
                // Try perpendicular directions if blocked
                foreach (var dir in GameSettings.DirectionsToCheck)
                {
                    if (dir == preferred.Reverse()) continue;
                    if (GhostBlackboard.Movement.TryMove(dir, canUseGate: true)) break;
                }
            }
        }
    }
}
