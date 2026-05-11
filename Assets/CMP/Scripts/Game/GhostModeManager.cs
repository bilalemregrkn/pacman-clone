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
            var warningTime = AssetDatabase.Instance.GameSettings.FrightenedWarningTime;
            var warningAt = duration - warningTime;
            if (warningAt > 0f)
            {
                await UniTask.WaitForSeconds(warningAt, cancellationToken: ct);
                if (ct.IsCancellationRequested) return;
                _signalBus.Fire(new FrightenedModeWarningSignal());
            }

            await UniTask.WaitForSeconds(Mathf.Min(duration, warningTime), cancellationToken: ct);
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

                var settings = AssetDatabase.Instance.GameSettings;
                if (dist > settings.CatchDistance * settings.CatchViewDistanceMultiplier) continue;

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
            var steps = Mathf.CeilToInt(delta.magnitude * 2f); // 0.5-unit steps to avoid skipping cells

            for (var i = 1; i < steps; i++)
            {
                var point = from + delta * (i / (float)steps);
                var cell = new Vector2Int(Mathf.FloorToInt(point.x + 0.5f), Mathf.FloorToInt(point.y + 0.5f));
                if (_mapGridData.GetCellAtOrDefault(cell, CellType.Wall) == CellType.Wall)
                    return false;
            }

            return true;
        }
    }
}
