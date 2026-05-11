using UnityEngine;
using UnityEngine.UI;

namespace CMP.Scripts
{
    public enum Direction
    {
        None,
        Left,
        Right,
        Up,
        Down
    }

    public class InputManager : MonoBehaviour
    {
        public Button LeftButton;
        public Button RightButton;
        public Button UpButton;
        public Button DownButton;

        private Direction _buttonDirection;

        private void Awake()
        {
            LeftButton.onClick.AddListener(() => _buttonDirection = Direction.Left);
            RightButton.onClick.AddListener(() => _buttonDirection = Direction.Right);
            UpButton.onClick.AddListener(() => _buttonDirection = Direction.Up);
            DownButton.onClick.AddListener(() => _buttonDirection = Direction.Down);
        }

        // Called directly from PacmanMovement.Tick — no Update caching,
        // so keyboard reads are always fresh for the current frame.
        public Direction GetDirection()
        {
#if UNITY_EDITOR
            if (Input.GetKey(KeyCode.LeftArrow)  || Input.GetKey(KeyCode.A)) return Direction.Left;
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) return Direction.Right;
            if (Input.GetKey(KeyCode.UpArrow)    || Input.GetKey(KeyCode.W)) return Direction.Up;
            if (Input.GetKey(KeyCode.DownArrow)  || Input.GetKey(KeyCode.S)) return Direction.Down;
#endif
            if (_buttonDirection != Direction.None)
            {
                var dir = _buttonDirection;
                _buttonDirection = Direction.None;
                return dir;
            }

            return Direction.None;
        }
    }
}
