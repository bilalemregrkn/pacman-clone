using UnityEngine;

namespace CMP.Scripts
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "PacMan/Game Settings")]
    public class GameSettings : ScriptableObject
    {
        public Color[] GhostColors = { Color.red, Color.cyan, Color.magenta };
        public Color FrightenedColor = new Color(0.2f, 0.2f, 1f);
        public float FrightenedDuration = 8f;

        public float AiMovementDuration = 0.25f;
        public float AiFrightenedMovementDuration = 0.4f;
        public float PacmanMovementDuration = 0.25f;
        public int AiCharacterCount = 3;
        public float[] AiJoinDelays = { 3f, 6f, 9f };
        public float CatchDistance = 0.4f;
        public float CatchViewDistanceMultiplier = 6f;
        public float FrightenedWarningTime = 3f;
        public float CameraPadding = 1f;
        public int BaitScore = 10;
        public int PowerBaitScore = 50;
        public int GhostEatenScore = 400;

        public static readonly Direction[] DirectionsToCheck =
            { Direction.Left, Direction.Right, Direction.Up, Direction.Down };
    }
}
