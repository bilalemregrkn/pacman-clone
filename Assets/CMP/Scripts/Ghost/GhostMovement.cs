using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace CMP.Scripts
{
    public class GhostMovement
    {
        private static readonly HashSet<CellType> DefaultMovable = new()
            { CellType.Empty, CellType.Pacman, CellType.JoinGameCell, CellType.AiSpawnZone };

        private static readonly HashSet<CellType> ExitMovable = new()
            { CellType.Empty, CellType.Pacman, CellType.JoinGameCell, CellType.AiSpawnZone, CellType.AiGate };

        private readonly GridData _gridData;
        private readonly Transform _transform;

        private Vector2Int _gridPosition;
        private Direction _currentDirection = Direction.None;

        private Tweener _moveTween;
        private bool _isMoving;
        private float _movementDurationOverride = -1f;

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
            if (!_isMoving)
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
            _gridPosition = target;
            _isMoving = true;

            var duration = _movementDurationOverride > 0f
                ? _movementDurationOverride
                : AssetDatabase.Instance.GameSettings.AiMovementDuration;

            _moveTween = _transform
                .DOMove(new Vector3(target.x, target.y, 0f), duration)
                .SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    _isMoving = false;
                    ReachedCell = true;
                });

            return true;
        }

        public void Teleport(Vector2Int position)
        {
            _moveTween?.Kill();
            _moveTween = null;
            _isMoving = false;
            _gridPosition = position;
            _transform.position = new Vector3(position.x, position.y, 0f);
            ReachedCell = false;
        }

        public float MovementDurationOverride
        {
            get => _movementDurationOverride;
            set
            {
                _movementDurationOverride = value;
                if (_isMoving && _moveTween != null)
                {
                    var progress = _moveTween.ElapsedPercentage();
                    _moveTween.Kill();
                    var newDuration = value > 0f
                        ? value
                        : AssetDatabase.Instance.GameSettings.AiMovementDuration;
                    _moveTween = _transform
                        .DOMove(new Vector3(_gridPosition.x, _gridPosition.y, 0f), newDuration * (1f - progress))
                        .SetEase(Ease.Linear)
                        .OnComplete(() =>
                        {
                            _isMoving = false;
                            ReachedCell = true;
                        });
                }
            }
        }
    }
}
