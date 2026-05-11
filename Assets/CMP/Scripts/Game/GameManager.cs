using System.Collections.Generic;
using App;
using CMP.Canvas;
using CMP.Scripts.Helper;
using Reflex.Attributes;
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

        [Inject] private IUpdateManager _updateManager;
        [Inject] private ISFXManager _sfxManager;
        [Inject] private ICanvasManager _canvasManager;
        [Inject] private ISignalBus _signalBus;
        [Inject] private ScoreManager _scoreManager;

        private Pacman _pacman;
        private readonly List<Ghost> _ghosts = new();
        private BaitManager _baitManager;
        private GhostModeManager _ghostModeManager;

        private void OnDestroy()
        {
            _signalBus.Unsubscribe<GameOverSignal>(OnGameOver);
            _signalBus.Unsubscribe<PacmanMovedSignal>(OnPacmanMoved);
            _signalBus.Unsubscribe<PacmanStartedMoveSignal>(OnPacmanStartedMove);
        }

        private void Start()
        {
            var inputManager = Instantiate(AssetDatabase.Instance.InputManagerPrefab);

            _signalBus.Subscribe<GameOverSignal>(OnGameOver);
            _signalBus.Subscribe<PacmanMovedSignal>(OnPacmanMoved);
            _signalBus.Subscribe<PacmanStartedMoveSignal>(OnPacmanStartedMove);

            _pacman = Instantiate(AssetDatabase.Instance.PacmanPrefab);
            _pacman.GetComponent<PacmanMovement>()?.Init(inputManager, _mapGridData, _updateManager, _signalBus);

            var settings = AssetDatabase.Instance.GameSettings;
            for (var i = 0; i < settings.AiCharacterCount; i++)
            {
                var ghost = Instantiate(AssetDatabase.Instance.Ghost);
                ghost.GhostIndex = i;
                ghost.Init(_mapGridData, _pacman, _signalBus, _updateManager, _sfxManager, _scoreManager);
                _ghosts.Add(ghost);
            }

            _baitManager = new BaitManager(_mapGridData, _signalBus, _sfxManager);
            _baitManager.SpawnBaits(_baitGridData);

            _ghostModeManager = new GhostModeManager(_mapGridData, _signalBus);

            CreateBackground(_mapGridData);
            AdjustCamera(_mapGridData);

            _canvasManager.Show<CanvasGameplay>();
            _sfxManager.Play(SFXType.START);
        }

        private void Update()
        {
            if (_ghostModeManager.GameMode == GameMode.GameOver) return;
            _ghostModeManager.Tick(_pacman.transform, _ghosts);
        }

        private void OnPacmanStartedMove(PacmanStartedMoveSignal signal)
        {
            if (_ghostModeManager.GameMode == GameMode.GameOver) return;
            if (_baitManager.OnPacmanStartedMove(signal))
                OnGameWon();
        }

        private void OnPacmanMoved(PacmanMovedSignal signal)
        {
            if (_ghostModeManager.GameMode == GameMode.GameOver) return;
            if (_baitManager.OnPacmanMoved(signal))
                OnGameWon();
        }

        private void OnGameWon()
        {
            _ghostModeManager.SetGameOver();
            _ghostModeManager.Dispose();
            _signalBus.Fire(new GameWonSignal());
            _updateManager.Unregister(_pacman.GetComponent<PacmanMovement>());
            foreach (var ghost in _ghosts)
                ghost.StopController();

            _sfxManager.StopLoop();
            _sfxManager.Play(SFXType.WON);
            _canvasManager.Hide<CanvasGameplay>();
            _canvasManager.Show<CanvasWon>();
        }

        private void OnGameOver(GameOverSignal _)
        {
            if (_ghostModeManager.GameMode == GameMode.GameOver) return;
            _ghostModeManager.SetGameOver();
            _ghostModeManager.Dispose();
            _pacman.PlayFailAnimation();
            _updateManager.Unregister(_pacman.GetComponent<PacmanMovement>());
            foreach (var ghost in _ghosts)
                ghost.StopController();

            _sfxManager.StopLoop();
            _sfxManager.Play(SFXType.FAIL);
            _canvasManager.Hide<CanvasGameplay>();
            _canvasManager.Show<CanvasFail>();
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
