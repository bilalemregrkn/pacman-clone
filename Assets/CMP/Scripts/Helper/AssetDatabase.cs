using UnityEngine;

namespace CMP.Scripts
{
    public class AssetDatabase
    {
        public static AssetDatabase Instance = new();

        public Pacman PacmanPrefab = Resources.Load<Pacman>("Pacman");
        public InputManager InputManagerPrefab = Resources.Load<InputManager>("InputManager");
        public Ghost Ghost = Resources.Load<Ghost>("Ghost");
        public MapVisualSettings MapVisualSettings = Resources.Load<MapVisualSettings>("MapVisualSettings");
        public BaitCommon BaitPrefab = Resources.Load<BaitCommon>("Bait-Common");
        public BaitPower PowerBaitPrefab = Resources.Load<BaitPower>("Bait-Power");
        public GameSettings GameSettings = Resources.Load<GameSettings>("GameSettings");
        
    }
}