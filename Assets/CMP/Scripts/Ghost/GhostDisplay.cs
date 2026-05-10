using UnityEngine;

namespace CMP.Scripts
{
    public class GhostDisplay : MonoBehaviour
    {
        private GhostEyes _eyes;

        public void Init(Color baseColor)
        {
            _eyes = GetComponentInChildren<GhostEyes>();
            GetComponent<SpriteRenderer>().color = baseColor;
        }

        public void UpdateDisplay(Direction currentDirection)
        {
            _eyes?.SetDirection(currentDirection);
        }
    }
}
