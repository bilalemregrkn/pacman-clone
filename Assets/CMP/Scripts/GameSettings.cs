using UnityEngine;

namespace CMP.Scripts
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "PacMan/Game Settings")]
    public class GameSettings : ScriptableObject
    {
        public Color[] GhostColors = { Color.red, Color.cyan, Color.magenta };

        public float AiMovementDuration = 0.25f;
        public float PacmanMovementDuration = 0.25f;
        public int AiCharacterCount = 3;
        public float[] AiJoinDelays = { 3f, 6f, 9f };
        public float CatchDistance = 0.4f;
        public float CameraPadding = 1f;

        public static readonly Direction[] DirectionsToCheck =
            { Direction.Left, Direction.Right, Direction.Up, Direction.Down };
    }
}
