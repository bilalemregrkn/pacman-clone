using App;
using CMP.Scripts.AiStates;
using UnityEngine;

namespace CMP.Scripts
{
    public class Ghost : MonoBehaviour
    {
        [HideInInspector] public int GhostIndex;

        private GhostStateMachine _controller;

        public void Init(GridData gridData, Pacman pacman, ISignalBus signalBus, IUpdateManager updateManager, ISFXManager sfxManager, ScoreManager scoreManager)
        {
            var settings = AssetDatabase.Instance.GameSettings;
            var display = GetComponent<GhostDisplay>();
            if (display != null)
            {
                var color = GhostIndex < settings.GhostColors.Length
                    ? settings.GhostColors[GhostIndex]
                    : Color.white;
                display.Init(color, signalBus);
            }

            var spawnCells = gridData.GetCoordsOfCellType(CellType.AiSpawnZone);
            var spawnPos = GhostIndex < spawnCells.Count ? spawnCells[GhostIndex] : spawnCells[0];

            var blackboard = new GhostBlackboard
            {
                Movement = new GhostMovement(transform, gridData, spawnPos),
                GridData = gridData,
                PacmanTransform = pacman.transform,
                GhostIndex = GhostIndex,
                Settings = settings,
                SpawnPosition = spawnPos,
                SignalBus = signalBus,
                UpdateManager = updateManager,
                SFXManager = sfxManager,
                ScoreManager = scoreManager,
            };

            _controller = new GhostStateMachine(blackboard, display);
            updateManager.Register(_controller);
        }

        public void StopController()
        {
            _controller?.Stop();
            GetComponent<GhostDisplay>()?.Cleanup();
        }
    }
}
