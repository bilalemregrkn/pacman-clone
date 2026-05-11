using App;
using UnityEngine;

namespace CMP.Scripts
{
    public class PacmanMovement : MonoBehaviour, IUpdatable
    {
        private static readonly System.Collections.Generic.HashSet<CellType> MovableCells = new()
            { CellType.Empty, CellType.Pacman, CellType.JoinGameCell };

        private IUpdateManager _updateManager;
        private ISignalBus _signalBus;
        private InputManager _inputManager;
        private GridData _gridData;
        private GameSettings _settings;

        private Vector2Int _gridPosition;
        private Vector2Int _moveFromGrid;
        private Direction _currentDirection = Direction.None;
        private Direction _bufferedDirection = Direction.None;

        private float _moveTimer;
        private bool _isMoving;
        private bool _midpointSignalFired;
        private Vector3 _moveFrom;
        private Vector3 _moveTo;

        public Vector2Int GridPosition => _gridPosition;

        public void Init(InputManager inputManager, GridData gridData, IUpdateManager updateManager, ISignalBus signalBus)
        {
            _inputManager = inputManager;
            _gridData = gridData;
            _updateManager = updateManager;
            _signalBus = signalBus;
            _settings = AssetDatabase.Instance.GameSettings;

            var spawnCoords = _gridData.GetCoordsOfCellType(CellType.Pacman);
            _gridPosition = spawnCoords[0];
            transform.position = new Vector3(_gridPosition.x, _gridPosition.y, 0f);

            _updateManager.Register(this);
        }

        public void Tick()
        {
            var input = _inputManager.GetDirection();
            if (input != Direction.None)
                _bufferedDirection = input;

            if (_isMoving)
            {
                TryReverseDirection();
                AdvanceMovement();
            }
            else
            {
                TryStartMovement();
            }
        }

        private void TryReverseDirection()
        {
            if (_bufferedDirection == Direction.None) return;
            if (_bufferedDirection != _currentDirection.Reverse()) return;

            _currentDirection = _bufferedDirection;
            _bufferedDirection = Direction.None;

            (_moveFrom, _moveTo) = (_moveTo, _moveFrom);
            (_gridPosition, _moveFromGrid) = (_moveFromGrid, _gridPosition);
            _moveTimer = _settings.PacmanMovementDuration - _moveTimer;
            _midpointSignalFired = false;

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

            var target = _gridPosition + direction.ToVector2Int();
            if (!_gridData.IsCellMovable(target, MovableCells)) return false;

            _currentDirection = direction;
            StartMove(target);
            return true;
        }

        private void StartMove(Vector2Int target)
        {
            _moveFromGrid = _gridPosition;
            _isMoving = true;
            _moveTimer = 0f;
            _midpointSignalFired = false;
            _moveFrom = transform.position;
            _moveTo = new Vector3(target.x, target.y, 0f);
            _gridPosition = target;

            transform.rotation = _currentDirection.ToQuaternion();
        }

        private void AdvanceMovement()
        {
            _moveTimer += Time.deltaTime;
            var duration = _settings.PacmanMovementDuration;
            var t = Mathf.Clamp01(_moveTimer / duration);
            transform.position = Vector3.Lerp(_moveFrom, _moveTo, t);

            if (!_midpointSignalFired && t >= 0.5f)
            {
                _midpointSignalFired = true;
                _signalBus.Fire(new PacmanStartedMoveSignal(_moveFromGrid, _gridPosition));
            }

            if (t >= 1f)
            {
                _isMoving = false;
                _signalBus.Fire(new PacmanMovedSignal(_gridPosition));
                TryStartMovement();
            }
        }
    }
}
