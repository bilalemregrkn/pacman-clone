using UnityEngine;

namespace CMP.Scripts
{
    public readonly struct PacmanMovedSignal
    {
        public readonly Vector2Int GridPosition;
        public PacmanMovedSignal(Vector2Int gridPosition) => GridPosition = gridPosition;
    }

    public readonly struct PacmanStartedMoveSignal
    {
        public readonly Vector2Int From;
        public readonly Vector2Int To;
        public PacmanStartedMoveSignal(Vector2Int from, Vector2Int to)
        {
            From = from;
            To = to;
        }
    }

    public readonly struct GameOverSignal { }

    public readonly struct ChaseModeSignal { }

    public readonly struct ScatterModeSignal { }

    public readonly struct BaitCollectedSignal
    {
        public readonly int Score;
        public BaitCollectedSignal(int score) => Score = score;
    }

    public readonly struct GameWonSignal { }

    public readonly struct FrightenedModeSignal { }

    public readonly struct FrightenedModeWarningSignal { }

    public readonly struct FrightenedModeEndedSignal { }

    public readonly struct ScoreChangedSignal
    {
        public readonly int Score;
        public ScoreChangedSignal(int score) => Score = score;
    }
}
