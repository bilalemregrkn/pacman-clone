using UnityEngine;

namespace CMP.Scripts
{
    public readonly struct PacmanMovedSignal
    {
        public readonly Vector2Int GridPosition;
        public PacmanMovedSignal(Vector2Int gridPosition) => GridPosition = gridPosition;
    }
}
