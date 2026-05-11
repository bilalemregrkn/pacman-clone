using System.Collections.Generic;
using UnityEngine;

namespace CMP.Scripts
{
    public enum CellType
    {
        Empty,
        Wall,
        AiSpawnZone,
        AiGate,
        Pacman,
        JoinGameCell,
        Bait,
        PowerBait,
        Invalid,
    }

    [CreateAssetMenu(fileName = "NewGridData", menuName = "PacMan/Grid Data")]
    public class GridData : ScriptableObject
    {
        public int Width;
        public int Height;
        public CellType[] Grid;
        public BrushContainer BrushContainer;

        public List<Vector2Int> GetCoordsOfCellType(CellType targetType)
        {
            var coords = new List<Vector2Int>();
            for (var i = 0; i < Grid.Length; i++)
            {
                if (Grid[i] == targetType)
                {
                    var y = i / Width;
                    var x = i - y * Width;
                    coords.Add(new Vector2Int(x,y));
                }
            }

            if (coords.Count == 0)
                throw new System.Exception($"[GridData] No cell of type '{targetType}' found in '{name}'.");
            return coords;
        }
        
        public bool GetInBounds(Vector2Int coords)
        {
            return coords.x >= 0 && coords.x < Width && coords.y >= 0 && coords.y < Height;
        }
        
        public CellType GetCellAtOrDefault(Vector2Int coords, CellType cellType)
        {
            return !GetInBounds(coords) ? cellType : GetCellAt(coords.x, coords.y);
        }
        
        public CellType GetCellAt(Vector2Int coords)
        {
            return GetCellAt(coords.x, coords.y);
        }
        
        public CellType GetCellAt(int x, int y)
        {
            return Grid[y * Width + x];
        }
        
        public void Replace(CellType oldType, CellType newType)
        {
            for (var i = 0; i < Grid.Length; i++)
                if (Grid[i] == oldType) Grid[i] = newType;
        }

        public bool IsCellMovable(Vector2Int cellCoords, ICollection<CellType> availableCells)
        {
            return GetInBounds(cellCoords) && availableCells.Contains(GetCellAt(cellCoords));
        }

        public List<(Vector2Int cell, CellType type)> GetAllOfTypes(params CellType[] types)
        {
            var result = new List<(Vector2Int, CellType)>();
            var typeSet = new HashSet<CellType>(types);
            for (var i = 0; i < Grid.Length; i++)
            {
                if (!typeSet.Contains(Grid[i])) continue;
                var y = i / Width;
                var x = i - y * Width;
                result.Add((new Vector2Int(x, y), Grid[i]));
            }
            return result;
        }
    }
}