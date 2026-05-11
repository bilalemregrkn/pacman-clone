using System.Collections.Generic;
using System.Threading;
using App;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace CMP.Scripts
{
    public class GhostModeManager
    {
        private readonly GridData _mapGridData;
        private readonly ISignalBus _signalBus;
        private GameMode _gameMode = GameMode.Scatter;

        private CancellationTokenSource _frightenedCts;
        private const float WarningThreshold = 3f;

        public GameMode GameMode => _gameMode;

        public GhostModeManager(GridData mapGridData, ISignalBus signalBus)
        {
            _mapGridData = mapGridData;
            _signalBus = signalBus;
            _signalBus.Subscribe<FrightenedModeSignal>(OnFrightenedMode);
        }

        public void Dispose()
        {
            _signalBus.Unsubscribe<FrightenedModeSignal>(OnFrightenedMode);
            CancelFrightened();
        }

        public void SetGameOver()
        {
            _gameMode = GameMode.GameOver;
            CancelFrightened();
        }

        public void Tick(Transform pacmanTransform, IReadOnlyList<Ghost> ghosts)
        {
            CheckLineOfSight(pacmanTransform, ghosts);
        }

        private void OnFrightenedMode(FrightenedModeSignal _)
        {
            CancelFrightened();
            _frightenedCts = new CancellationTokenSource();
            RunFrightenedTimerAsync(
                AssetDatabase.Instance.GameSettings.FrightenedDuration,
                _frightenedCts.Token).Forget();
        }

        private async UniTaskVoid RunFrightenedTimerAsync(float duration, CancellationToken ct)
        {
            var warningAt = duration - WarningThreshold;
            if (warningAt > 0f)
            {
                await UniTask.WaitForSeconds(warningAt, cancellationToken: ct);
                if (ct.IsCancellationRequested) return;
                _signalBus.Fire(new FrightenedModeWarningSignal());
            }

            await UniTask.WaitForSeconds(Mathf.Min(duration, WarningThreshold), cancellationToken: ct);
            if (ct.IsCancellationRequested) return;

            _signalBus.Fire(new FrightenedModeEndedSignal());
        }

        private void CancelFrightened()
        {
            if (_frightenedCts == null) return;
            _frightenedCts.Cancel();
            _frightenedCts.Dispose();
            _frightenedCts = null;
        }

        private void CheckLineOfSight(Transform pacmanTransform, IReadOnlyList<Ghost> ghosts)
        {
            var pacmanPos = pacmanTransform.position;
            var anyGhostSeenPacman = false;

            foreach (var ghost in ghosts)
            {
                var ghostPos = ghost.transform.position;
                var dist = (pacmanPos - ghostPos).magnitude;

                if (dist > AssetDatabase.Instance.GameSettings.CatchDistance * 6f) continue;

                if (HasLineOfSight(ghostPos, pacmanPos))
                {
                    anyGhostSeenPacman = true;
                    break;
                }
            }

            if (anyGhostSeenPacman && _gameMode == GameMode.Scatter)
            {
                _gameMode = GameMode.Chase;
                _signalBus.Fire(new ChaseModeSignal());
            }
            else if (!anyGhostSeenPacman && _gameMode == GameMode.Chase)
            {
                _gameMode = GameMode.Scatter;
                _signalBus.Fire(new ScatterModeSignal());
            }
        }

        private bool HasLineOfSight(Vector3 from, Vector3 to)
        {
            var delta = to - from;
            var steps = Mathf.CeilToInt(delta.magnitude);

            for (var i = 1; i < steps; i++)
            {
                var point = from + delta * (i / (float)steps);
                var cell = new Vector2Int(Mathf.RoundToInt(point.x), Mathf.RoundToInt(point.y));
                if (_mapGridData.GetCellAtOrDefault(cell, CellType.Wall) == CellType.Wall)
                    return false;
            }

            return true;
        }
    }
}
