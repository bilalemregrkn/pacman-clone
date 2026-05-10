using UnityEngine;

namespace CMP.Scripts
{
    public class GhostEyes : MonoBehaviour
    {
        public Transform LeftPupil;
        public Transform RightPupil;

        private float PupilOffset = 0.4f;

        public void SetDirection(Direction direction)
        {
            var pos = direction switch
            {
                Direction.Left  => new Vector2(-PupilOffset, 0f),
                Direction.Right => new Vector2( PupilOffset, 0f),
                Direction.Up    => new Vector2(0f,  PupilOffset),
                Direction.Down  => new Vector2(0f, -PupilOffset),
                _               => Vector2.zero,
            };

            if (LeftPupil  != null) LeftPupil.localPosition  = pos;
            if (RightPupil != null) RightPupil.localPosition = pos;
        }
    }
}
