using System.Collections.Generic;
using App;
using UnityEngine;

namespace CMP.Scripts
{
    public class PacmanMovement : MonoBehaviour, IUpdatable
    {
        private static readonly List<CellType> MovableCells = new()
            { CellType.Empty, CellType.Pacman, CellType.JoinGameCell };

        private InputManager _inputManager;
        private GridData _gridData;

        private Vector2Int _gridPosition;
        private Direction _currentDirection = Direction.None;
        private Direction _bufferedDirection = Direction.None;

        private float _moveTimer;
        private bool _isMoving;
        private Vector3 _moveFrom;
        private Vector3 _moveTo;

        public Vector2Int GridPosition => _gridPosition;

        private void Start()
        {
            _inputManager = ServiceLocator.Get<InputManager>();
            _gridData = ServiceLocator.Get<GridData>();

            var spawnCoords = _gridData.GetCoordsOfCellType(CellType.Pacman);
            _gridPosition = spawnCoords[0];
            transform.position = new Vector3(_gridPosition.x, _gridPosition.y, 0f);

            ServiceLocator.Get<UpdateManager>().Register(this);
        }

        public void Tick()
        {
            BufferInput();

            if (_isMoving)
            {
                TryReverseDirection();
                AdvanceMovement();
            }
            else
                TryStartMovement();
        }

        private void BufferInput()
        {
            var input = _inputManager.ConsumeInput();
            if (input != Direction.None)
                _bufferedDirection = input;
        }

        private void TryReverseDirection()
        {
            if (_bufferedDirection == Direction.None) return;
            if (_bufferedDirection != _currentDirection.Reverse()) return;

            _currentDirection = _bufferedDirection;
            _bufferedDirection = Direction.None;

            // Swap endpoints and mirror the timer so the sprite doesn't jump
            (_moveFrom, _moveTo) = (_moveTo, _moveFrom);
            _moveTimer = AssetDatabase.Instance.GameSettings.PacmanMovementDuration - _moveTimer;
            _gridPosition = Vector2Int.RoundToInt(_moveTo);

            transform.rotation = _currentDirection.ToQuaternion();
        }

        private void TryStartMovement()
        {
            if (TryMove(_bufferedDirection))
            {
                _bufferedDirection = Direction.None;
                return;
            }

            TryMove(_currentDirection);
        }

        private bool TryMove(Direction direction)
        {
            if (direction == Direction.None) return false;

            var targetCell = _gridPosition + direction.ToVector2Int();
            if (!_gridData.IsCellMovable(targetCell, MovableCells)) return false;

            _currentDirection = direction;
            StartMove(targetCell);
            return true;
        }

        private void StartMove(Vector2Int target)
        {
            var from = _gridPosition;
            _isMoving = true;
            _moveTimer = 0f;
            _moveFrom = transform.position;
            _moveTo = new Vector3(target.x, target.y, 0f);
            _gridPosition = target;

            transform.rotation = _currentDirection.ToQuaternion();
            SignalBus.Instance.Fire(new PacmanStartedMoveSignal(from, target));
        }

        private void AdvanceMovement()
        {
            _moveTimer += Time.deltaTime;
            var t = Mathf.Clamp01(_moveTimer / AssetDatabase.Instance.GameSettings.PacmanMovementDuration);
            transform.position = Vector3.Lerp(_moveFrom, _moveTo, t);

            if (t >= 1f)
            {
                _isMoving = false;
                SignalBus.Instance.Fire(new PacmanMovedSignal(_gridPosition));
                TryStartMovement();
            }
        }
    }
}
