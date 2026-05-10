using App;
using UnityEngine;

namespace CMP.Scripts
{
    public class Ghost : MonoBehaviour
    {
        public GameObject LeftEye;
        public GameObject RightEye;

        [HideInInspector] public int GhostIndex;

        private GhostController _controller;

        private void Start()
        {
            var gridData = ServiceLocator.Get<GridData>();
            var pacman = ServiceLocator.Get<Pacman>();
            var spawnCells = gridData.GetCoordsOfCellType(CellType.AiSpawnZone);

            var spawnPos = GhostIndex < spawnCells.Count ? spawnCells[GhostIndex] : spawnCells[0];
            var movement = new GhostMovement(transform, gridData, spawnPos);
            _controller = new GhostController(movement, gridData, pacman.transform, GhostIndex);

            ServiceLocator.Get<UpdateManager>().Register(_controller);
        }

        public void StopController()
        {
            _controller?.Stop();
        }
    }
}
