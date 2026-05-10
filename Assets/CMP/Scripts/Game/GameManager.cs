using System.Collections.Generic;
using App;
using CMP.Scripts.Helper;
using UnityEngine;

namespace CMP.Scripts
{
    public enum GameMode
    {
        Scatter,
        Chase,
        GameOver,
    }

    public class GameManager : MonoBehaviour
    {
        [SerializeField] private GridData _mapGridData;
        [SerializeField] private GridData _baitGridData;

        private Pacman _pacman;
        private InputManager _inputManager;
        private GameMode _gameMode = GameMode.Scatter;
        private readonly List<Ghost> _ghosts = new();
        private readonly Dictionary<Vector2Int, BaitBase> _baits = new();
        private readonly Dictionary<Vector2, BaitBase> _midpointBaits = new();
        private int _remainingBaits;
        private float _frightenedTimer;

        private void Awake()
        {
            _inputManager = Instantiate(AssetDatabase.Instance.InputManagerPrefab);

            ServiceLocator.Register<InputManager>(_inputManager);
            ServiceLocator.Register<GridData>(_mapGridData);

            SignalBus.Instance.Subscribe<GameOverSignal>(OnGameOver);
            SignalBus.Instance.Subscribe<PacmanMovedSignal>(OnPacmanMoved);
            SignalBus.Instance.Subscribe<PacmanStartedMoveSignal>(OnPacmanStartedMove);
            SignalBus.Instance.Subscribe<FrightenedModeSignal>(OnFrightenedMode);
        }

        private void Start()
        {
            _pacman = Instantiate(AssetDatabase.Instance.PacmanPrefab);

            var settings = AssetDatabase.Instance.GameSettings;
            for (var i = 0; i < settings.AiCharacterCount; i++)
            {
                var ghost = Instantiate(AssetDatabase.Instance.Ghost);
                ghost.GhostIndex = i;
                _ghosts.Add(ghost);
            }

            SpawnBaits(_baitGridData);

            CreateBackground(_mapGridData);
            AdjustCamera(_mapGridData);

            ServiceLocator.Get<CanvasManager>().Show<CanvasGameplay>();
        }

        private void SpawnBaits(GridData dataGrid)
        {
            if (dataGrid == null) return;

            var allowedBrushes = dataGrid.BrushContainer?.Brushes;

            for (var i = 0; i < dataGrid.Grid.Length; i++)
            {
                var cellType = dataGrid.Grid[i];
                if (allowedBrushes != null && !allowedBrushes.Contains(cellType)) continue;

                var y = i / dataGrid.Width;
                var x = i - y * dataGrid.Width;
                var cell = new Vector2Int(x, y);

                if (!_mapGridData.GetInBounds(cell)) continue;

                BaitBase prefab = cellType switch
                {
                    CellType.Bait      => AssetDatabase.Instance.BaitPrefab,
                    CellType.PowerBait => AssetDatabase.Instance.PowerBaitPrefab,
                    _                  => null,
                };
                if (prefab == null) continue;

                var bait = Instantiate(prefab, new Vector3(cell.x, cell.y, 0f), Quaternion.identity);
                _baits[cell] = bait;
            }

            _remainingBaits = _baits.Count;
            SpawnIntermediateBaits();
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

                    var bait = Instantiate(AssetDatabase.Instance.BaitPrefab,
                        new Vector3(midpoint.x, midpoint.y, 0f), Quaternion.identity);
                    _midpointBaits[midpoint] = bait;
                }
            }

            _remainingBaits += _midpointBaits.Count;
        }

        private void OnPacmanStartedMove(PacmanStartedMoveSignal signal)
        {
            if (_gameMode == GameMode.GameOver) return;

            var midpoint = new Vector2(
                (signal.From.x + signal.To.x) / 2f,
                (signal.From.y + signal.To.y) / 2f);

            if (!_midpointBaits.TryGetValue(midpoint, out var midBait)) return;
            if (!midBait.gameObject.activeSelf) return;

            midBait.Collect();
            _remainingBaits--;

            if (_remainingBaits <= 0)
                OnGameWon();
        }

        private void OnPacmanMoved(PacmanMovedSignal signal)
        {
            if (_gameMode == GameMode.GameOver) return;
            if (!_baits.TryGetValue(signal.GridPosition, out var bait)) return;
            if (!bait.gameObject.activeSelf) return;

            bait.Collect();
            _remainingBaits--;

            if (_remainingBaits <= 0)
                OnGameWon();
        }

        private void OnGameWon()
        {
            _gameMode = GameMode.GameOver;
            SignalBus.Instance.Fire(new GameWonSignal());
            ServiceLocator.Get<UpdateManager>().Unregister(_pacman.GetComponent<PacmanMovement>());
            foreach (var ghost in _ghosts)
                ghost.StopController();

            ServiceLocator.Get<SFXManager>()?.Play(SFXType.WON);
            var canvas = ServiceLocator.Get<CanvasManager>();
            canvas.Hide<CanvasGameplay>();
            canvas.Show<CanvasWon>();
        }

        private void Update()
        {
            if (_gameMode == GameMode.GameOver) return;
            CheckLineOfSight();
            TickFrightenedTimer();
        }

        private void OnFrightenedMode(FrightenedModeSignal _)
        {
            _frightenedTimer = AssetDatabase.Instance.GameSettings.FrightenedDuration;
        }

        private void TickFrightenedTimer()
        {
            if (_frightenedTimer <= 0f) return;

            _frightenedTimer -= Time.deltaTime;
            if (_frightenedTimer <= 0f)
            {
                _frightenedTimer = 0f;
                SignalBus.Instance.Fire(new FrightenedModeEndedSignal());
            }
        }

        private void CheckLineOfSight()
        {
            var pacmanPos = _pacman.transform.position;
            var pacmanMovement = _pacman.GetComponent<PacmanMovement>();
            if (pacmanMovement == null) return;

            bool anyGhostSeenPacman = false;

            foreach (var ghost in _ghosts)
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
                SignalBus.Instance.Fire(new ChaseModeSignal());
            }
            else if (!anyGhostSeenPacman && _gameMode == GameMode.Chase)
            {
                _gameMode = GameMode.Scatter;
                SignalBus.Instance.Fire(new ScatterModeSignal());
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

        private void OnGameOver(GameOverSignal _)
        {
            if (_gameMode == GameMode.GameOver) return;
            _gameMode = GameMode.GameOver;
            _pacman.PlayFailAnimation();
            ServiceLocator.Get<UpdateManager>().Unregister(_pacman.GetComponent<PacmanMovement>());
            foreach (var ghost in _ghosts)
                ghost.StopController();

            ServiceLocator.Get<SFXManager>()?.Play(SFXType.FAIL);
            var canvas = ServiceLocator.Get<CanvasManager>();
            canvas.Hide<CanvasGameplay>();
            canvas.Show<CanvasFail>();
        }

        private void CreateBackground(GridData gridData)
        {
            var targetTexture = MapTextureGenerator.Generate(gridData, AssetDatabase.Instance.MapVisualSettings);
            var textureObject = new GameObject("MapTexture");
            textureObject.transform.position = new Vector3(-0.5f, -0.5f, 0f);
            var targetSprite = Sprite.Create(targetTexture,
                new Rect(0f, 0f, targetTexture.width, targetTexture.height),
                Vector2.zero, AssetDatabase.Instance.MapVisualSettings.pixelsPerCell);
            var spriteRenderer = textureObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = targetSprite;
            spriteRenderer.sortingOrder = -1;
        }

        private void AdjustCamera(GridData gridData)
        {
            var mainCamera = Camera.main;
            var aspectRatio = (float)Screen.width / Screen.height;
            var padding = AssetDatabase.Instance.GameSettings.CameraPadding;
            mainCamera.orthographicSize = Mathf.Max(
                gridData.Height / 2f + padding,
                gridData.Width / 2f / aspectRatio + padding);
            mainCamera.transform.position = new Vector3(
                gridData.Width / 2f - 0.5f,
                gridData.Height / 2f - 0.5f,
                -10f);
        }
    }
}
