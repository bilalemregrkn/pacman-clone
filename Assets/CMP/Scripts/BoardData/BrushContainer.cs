using System.Collections.Generic;
using UnityEngine;

namespace CMP.Scripts
{
    [CreateAssetMenu(fileName = "NewBrushContainer", menuName = "PacMan/Brush Container")]
    public class BrushContainer : ScriptableObject
    {
        public List<CellType> Brushes;
    }
}
