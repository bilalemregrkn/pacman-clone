using System.Collections.Generic;
using App;
using UnityEngine;

namespace CMP.Scripts
{
    public class BaitManager
    {
        private static readonly string[] BaitCollectKeys = { SFXType.BAIT_COLLECT, SFXType.BAIT_COLLECT_ALT };

        private readonly GridData _mapGridData;
        private readonly ISignalBus _signalBus;
        private readonly ISFXManager _sfxManager;
        private readonly Dictionary<Vector2Int, BaitBase> _baits = new();
        private readonly Dictionary<Vector2, BaitBase> _midpointBaits = new();
        private int _remainingBaits;
        private int _baitCollectToggle;

        public BaitManager(GridData mapGridData, ISignalBus signalBus, ISFXManager sfxManager)
        {
            _mapGridData = mapGridData;
            _signalBus = signalBus;
            _sfxManager = sfxManager;
        }

        public void SpawnBaits(GridData baitGridData)
        {
            if (baitGridData == null) return;

            var allowedBrushes = baitGridData.BrushContainer?.Brushes;

            for (var i = 0; i < baitGridData.Grid.Length; i++)
            {
                var cellType = baitGridData.Grid[i];
                if (allowedBrushes != null && !allowedBrushes.Contains(cellType)) continue;

                var y = i / baitGridData.Width;
                var x = i - y * baitGridData.Width;
                var cell = new Vector2Int(x, y);

                if (!_mapGridData.GetInBounds(cell)) continue;

                BaitBase prefab = cellType switch
                {
                    CellType.Bait      => AssetDatabase.Instance.BaitPrefab,
                    CellType.PowerBait => AssetDatabase.Instance.PowerBaitPrefab,
                    _                  => null,
                };
                if (prefab == null) continue;

                var bait = Object.Instantiate(prefab, new Vector3(cell.x, cell.y, 0f), Quaternion.identity);
                _baits[cell] = bait;
            }

            _remainingBaits = _baits.Count;
            SpawnIntermediateBaits();
        }

        private string ResolveSFXKey(BaitBase bait)
        {
            var key = bait.GetSFXKey();
            if (key != SFXType.BAIT_COLLECT) return key;
            var result = BaitCollectKeys[_baitCollectToggle];
            _baitCollectToggle = (_baitCollectToggle + 1) % BaitCollectKeys.Length;
            return result;
        }

        private void SpawnIntermediateBaits()
        {
            var existing = new List<Vector2Int>(_baits.Keys);

            foreach (var cell in existing)
            {
                foreach (var dir in GameSettings.DirectionsToCheck)
                {
                    var neighbor = cell + dir.ToVector2Int();
                    if (!_baits.ContainsKey(neighbor)) continue;

                    var midpoint = new Vector2(
                        (cell.x + neighbor.x) / 2f,
                        (cell.y + neighbor.y) / 2f);

                    if (_midpointBaits.ContainsKey(midpoint)) continue;

                    var bait = Object.Instantiate(AssetDatabase.Instance.BaitPrefab,
                        new Vector3(midpoint.x, midpoint.y, 0f), Quaternion.identity);
                    _midpointBaits[midpoint] = bait;
                }
            }

            _remainingBaits += _midpointBaits.Count;
        }

        public bool OnPacmanStartedMove(PacmanStartedMoveSignal signal)
        {
            var midpoint = new Vector2(
                (signal.From.x + signal.To.x) / 2f,
                (signal.From.y + signal.To.y) / 2f);

            if (!_midpointBaits.TryGetValue(midpoint, out var midBait)) return false;
            if (!midBait.gameObject.activeSelf) return false;

            CollectBait(midBait);
            return _remainingBaits <= 0;
        }

        public bool OnPacmanMoved(PacmanMovedSignal signal)
        {
            if (!_baits.TryGetValue(signal.GridPosition, out var bait)) return false;
            if (!bait.gameObject.activeSelf) return false;

            CollectBait(bait);
            return _remainingBaits <= 0;
        }

        private void CollectBait(BaitBase bait)
        {
            _sfxManager.Play(ResolveSFXKey(bait));
            _signalBus.Fire(new BaitCollectedSignal(bait.GetScore()));
            if (bait.TriggersFrightened)
                _signalBus.Fire(new FrightenedModeSignal());
            bait.Collect();
            _remainingBaits--;
        }
    }
}
