using UnityEngine;

namespace CMP.Scripts
{
    public class AssetDatabase
    {
        private static AssetDatabase _instance;
        public static AssetDatabase Instance => _instance ??= new AssetDatabase();

        public readonly Pacman PacmanPrefab;
        public readonly InputManager InputManagerPrefab;
        public readonly Ghost Ghost;
        public readonly MapVisualSettings MapVisualSettings;
        public readonly BaitCommon BaitPrefab;
        public readonly BaitPower PowerBaitPrefab;
        public readonly GameSettings GameSettings;

        private AssetDatabase()
        {
            PacmanPrefab = Resources.Load<Pacman>("Pacman");
            InputManagerPrefab = Resources.Load<InputManager>("InputManager");
            Ghost = Resources.Load<Ghost>("Ghost");
            MapVisualSettings = Resources.Load<MapVisualSettings>("MapVisualSettings");
            BaitPrefab = Resources.Load<BaitCommon>("Bait-Common");
            PowerBaitPrefab = Resources.Load<BaitPower>("Bait-Power");
            GameSettings = Resources.Load<GameSettings>("GameSettings");
        }
    }
}
