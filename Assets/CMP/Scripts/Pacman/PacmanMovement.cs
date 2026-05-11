using App;
using DG.Tweening;
using UnityEngine;

namespace CMP.Scripts
{
    public class PacmanMovement : MonoBehaviour, IUpdatable
    {
        private static readonly System.Collections.Generic.List<CellType> MovableCells = new()
            { CellType.Empty, CellType.Pacman, CellType.JoinGameCell };

        private IUpdateManager _updateManager;
        private ISignalBus _signalBus;
        private InputManager _inputManager;
        private GridData _gridData;

        private Vector2Int _gridPosition;
        private Vector2Int _targetPosition;
        private Direction _currentDirection = Direction.None;
        private Direction _bufferedDirection = Direction.None;

        private Tweener _moveTween;
        private bool _isMoving;

        public Vector2Int GridPosition => _gridPosition;

        public void Init(InputManager inputManager, GridData gridData, IUpdateManager updateManager, ISignalBus signalBus)
        {
            _inputManager = inputManager;
            _gridData = gridData;
            _updateManager = updateManager;
            _signalBus = signalBus;

            var spawnCoords = _gridData.GetCoordsOfCellType(CellType.Pacman);
            _gridPosition = spawnCoords[0];
            _targetPosition = _gridPosition;
            transform.position = new Vector3(_gridPosition.x, _gridPosition.y, 0f);

            _updateManager.Register(this);
        }

        public void Tick()
        {
            BufferInput();

            if (_isMoving)
                TryReverseDirection();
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

            _moveTween?.Kill();

            _currentDirection = _bufferedDirection;
            _bufferedDirection = Direction.None;

            // swap logical positions and retween from current world position to previous cell
            (_gridPosition, _targetPosition) = (_targetPosition, _gridPosition);

            transform.rotation = _currentDirection.ToQuaternion();
            _signalBus.Fire(new PacmanStartedMoveSignal(_targetPosition, _gridPosition));

            var duration = AssetDatabase.Instance.GameSettings.PacmanMovementDuration;
            _moveTween = transform
                .DOMove(new Vector3(_gridPosition.x, _gridPosition.y, 0f), duration)
                .SetEase(Ease.Linear)
                .OnComplete(OnMoveComplete);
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
            _targetPosition = target;
            _isMoving = true;

            transform.rotation = _currentDirection.ToQuaternion();
            _signalBus.Fire(new PacmanStartedMoveSignal(_gridPosition, target));
            _gridPosition = target;

            var duration = AssetDatabase.Instance.GameSettings.PacmanMovementDuration;
            _moveTween = transform
                .DOMove(new Vector3(target.x, target.y, 0f), duration)
                .SetEase(Ease.Linear)
                .OnComplete(OnMoveComplete);

            return true;
        }

        private void OnMoveComplete()
        {
            _isMoving = false;
            _signalBus.Fire(new PacmanMovedSignal(_gridPosition));
            TryStartMovement();
        }
    }
}
