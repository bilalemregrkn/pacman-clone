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

        Direction _currentDirection;
        
        private void Awake()
        {
            LeftButton.onClick.AddListener(() =>
            {
                _currentDirection = Direction.Left;
            });
            RightButton.onClick.AddListener(() =>
            {
                _currentDirection = Direction.Right;
            });
            UpButton.onClick.AddListener(() =>
            {
                _currentDirection = Direction.Up;
            });
            DownButton.onClick.AddListener(() =>
            {
                _currentDirection = Direction.Down;
            });
        }

#if UNITY_EDITOR
        private void Update()
        {
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
                _currentDirection = Direction.Left;
            else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
                _currentDirection = Direction.Right;
            else if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
                _currentDirection = Direction.Up;
            else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
                _currentDirection = Direction.Down;
        }
#endif

        public Direction ConsumeInput()
        {
            var dir = _currentDirection;
            _currentDirection = Direction.None;
            return dir;
        }
    }
}