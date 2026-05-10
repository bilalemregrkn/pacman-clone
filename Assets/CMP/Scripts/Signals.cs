using UnityEngine;

namespace CMP.Scripts
{
    public readonly struct PacmanMovedSignal
    {
        public readonly Vector2Int GridPosition;
        public PacmanMovedSignal(Vector2Int gridPosition) => GridPosition = gridPosition;
    }

    public readonly struct GameOverSignal { }

    public readonly struct ChaseModeSignal { }

    public readonly struct ScatterModeSignal { }

    public readonly struct BaitCollectedSignal { }

    public readonly struct GameWonSignal { }
}
