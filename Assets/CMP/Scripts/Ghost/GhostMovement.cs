using System.Collections.Generic;
using UnityEngine;

namespace CMP.Scripts
{
    public class GhostMovement
    {
        private static readonly List<CellType> DefaultMovable = new()
            { CellType.Empty, CellType.Pacman, CellType.JoinGameCell, CellType.AiSpawnZone };

        private static readonly List<CellType> ExitMovable = new()
            { CellType.Empty, CellType.Pacman, CellType.JoinGameCell, CellType.AiSpawnZone, CellType.AiGate };

        private readonly GridData _gridData;
        private readonly Transform _transform;

        private Vector2Int _gridPosition;
        private Direction _currentDirection = Direction.None;

        private float _moveTimer;
        private bool _isMoving;
        private Vector3 _moveFrom;
        private Vector3 _moveTo;

        public Vector2Int GridPosition => _gridPosition;
        public Vector3 WorldPosition => _transform.position;
        public Direction CurrentDirection => _currentDirection;
        public bool IsMoving => _isMoving;
        public bool ReachedCell { get; private set; }

        public GhostMovement(Transform transform, GridData gridData, Vector2Int startPosition)
        {
            _transform = transform;
            _gridData = gridData;
            _gridPosition = startPosition;
            _transform.position = new Vector3(startPosition.x, startPosition.y, 0f);
        }

        public void Tick()
        {
            ReachedCell = false;
            if (_isMoving)
                AdvanceMovement();
            else
                ReachedCell = true;
        }

        public bool TryMove(Direction direction, bool canUseGate = false)
        {
            if (_isMoving) return false;
            if (direction == Direction.None) return false;

            var target = _gridPosition + direction.ToVector2Int();
            var movable = canUseGate ? ExitMovable : DefaultMovable;
            if (!_gridData.IsCellMovable(target, movable)) return false;

            _currentDirection = direction;
            _isMoving = true;
            _moveTimer = 0f;
            _moveFrom = _transform.position;
            _moveTo = new Vector3(target.x, target.y, 0f);
            _gridPosition = target;
            return true;
        }

        public void Teleport(Vector2Int position)
        {
            _gridPosition = position;
            _transform.position = new Vector3(position.x, position.y, 0f);
            _isMoving = false;
        }

        private float _movementDurationOverride = -1f;
        public float MovementDurationOverride
        {
            get => _movementDurationOverride;
            set
            {
                if (_isMoving)
                {
                    var t = Mathf.Clamp01(_moveTimer / CurrentMovementDuration);
                    _movementDurationOverride = value;
                    _moveTimer = t * CurrentMovementDuration;
                }
                else
                {
                    _movementDurationOverride = value;
                }
            }
        }

        private float CurrentMovementDuration => _movementDurationOverride > 0f
            ? _movementDurationOverride
            : AssetDatabase.Instance.GameSettings.AiMovementDuration;

        private void AdvanceMovement()
        {
            _moveTimer += Time.deltaTime;
            var t = Mathf.Clamp01(_moveTimer / CurrentMovementDuration);
            _transform.position = Vector3.Lerp(_moveFrom, _moveTo, t);

            if (t >= 1f)
            {
                _isMoving = false;
                ReachedCell = true;
            }
        }
    }
}
