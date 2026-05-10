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
        private Pacman _pacman;
        private InputManager _inputManager;
        private GameMode _gameMode = GameMode.Scatter;
        private readonly List<Ghost> _ghosts = new();
        private readonly Dictionary<Vector2Int, Bait> _baits = new();
        private int _remainingBaits;

        private void Awake()
        {
            var gridData = AssetDatabase.Instance.GridData;
            _inputManager = Instantiate(AssetDatabase.Instance.InputManagerPrefab);

            ServiceLocator.Register<InputManager>(_inputManager);
            ServiceLocator.Register<GridData>(gridData);

            SignalBus.Instance.Subscribe<GameOverSignal>(OnGameOver);
            SignalBus.Instance.Subscribe<PacmanMovedSignal>(OnPacmanMoved);
        }

        private void Start()
        {
            var gridData = AssetDatabase.Instance.GridData;

            // Instantiate Pacman first so it registers with ServiceLocator before ghosts query it
            // (Unity calls Awake immediately on Instantiate, before returning here)
            _pacman = Instantiate(AssetDatabase.Instance.PacmanPrefab);

            var settings = AssetDatabase.Instance.GameSettings;
            for (var i = 0; i < settings.AiCharacterCount; i++)
            {
                var ghost = Instantiate(AssetDatabase.Instance.Ghost);
                ghost.GhostIndex = i;
                _ghosts.Add(ghost);
            }

            SpawnBaits(gridData);
            CreateBackground(gridData);
            AdjustCamera(gridData);
        }

        private void SpawnBaits(GridData gridData)
        {
            var baitPrefab = AssetDatabase.Instance.BaitPrefab;
            var reachable = GetPacmanReachableCells(gridData);

            foreach (var cell in reachable)
            {
                if (gridData.GetCellAt(cell) != CellType.Empty) continue;
                var bait = Instantiate(baitPrefab, new Vector3(cell.x, cell.y, 0f), Quaternion.identity);
                _baits[cell] = bait;
            }

            _remainingBaits = _baits.Count;
        }

        private HashSet<Vector2Int> GetPacmanReachableCells(GridData gridData)
        {
            var start = gridData.GetCoordsOfCellType(CellType.Pacman)[0];
            var visited = new HashSet<Vector2Int> { start };
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var dir in GameSettings.DirectionsToCheck) // static — direction list never changes
                {
                    var next = current + dir.ToVector2Int();
                    if (visited.Contains(next)) continue;
                    var cell = gridData.GetCellAtOrDefault(next, CellType.Wall);
                    if (cell != CellType.Empty && cell != CellType.JoinGameCell) continue;
                    visited.Add(next);
                    queue.Enqueue(next);
                }
            }

            return visited;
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
        }

        private void Update()
        {
            if (_gameMode == GameMode.GameOver) return;
            CheckLineOfSight();
        }

        private void CheckLineOfSight()
        {
            var pacmanPos = _pacman.transform.position;
            var pacmanMovement = _pacman.GetComponent<PacmanMovement>();
            if (pacmanMovement == null) return;

            var gridData = AssetDatabase.Instance.GridData;
            bool anyGhostSeenPacman = false;

            foreach (var ghost in _ghosts)
            {
                var ghostPos = ghost.transform.position;
                var delta = pacmanPos - ghostPos;
                var dist = delta.magnitude;

                // Only check ghosts within a relevant range
                if (dist > AssetDatabase.Instance.GameSettings.CatchDistance * 6f) continue;

                // Cast a ray between ghost and pacman checking for walls
                if (HasLineOfSight(ghostPos, pacmanPos, gridData))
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

        private bool HasLineOfSight(Vector3 from, Vector3 to, GridData gridData)
        {
            var delta = to - from;
            var dist = delta.magnitude;
            var steps = Mathf.CeilToInt(dist);

            for (var i = 1; i < steps; i++)
            {
                var point = from + delta * (i / (float)steps);
                var cell = new Vector2Int(Mathf.RoundToInt(point.x), Mathf.RoundToInt(point.y));
                var cellType = gridData.GetCellAtOrDefault(cell, CellType.Wall);
                if (cellType == CellType.Wall)
                    return false;
            }

            return true;
        }

        private void OnGameOver(GameOverSignal _)
        {
            if (_gameMode == GameMode.GameOver) return;
            _gameMode = GameMode.GameOver;
            _pacman.PlayFailAnimation();
            ServiceLocator.Get<UpdateManager>().Unregister(
                _pacman.GetComponent<PacmanMovement>()
            );
            foreach (var ghost in _ghosts)
                ghost.StopController();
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
            var halfH = gridData.Height / 2f + AssetDatabase.Instance.GameSettings.CameraPadding;
            var halfW = gridData.Width / 2f / aspectRatio + AssetDatabase.Instance.GameSettings.CameraPadding;
            mainCamera.orthographicSize = Mathf.Max(halfH, halfW);
            mainCamera.transform.position = new Vector3(
                gridData.Width / 2f - 0.5f,
                gridData.Height / 2f - 0.5f,
                -10f);
        }
    }
}
