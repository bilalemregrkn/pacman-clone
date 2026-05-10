using System.Collections.Generic;
using UnityEngine;

namespace CMP.Scripts.Canvas
{
    [CreateAssetMenu(fileName = "CanvasSettings", menuName = "PacMan/Canvas Settings")]
    public class CanvasSettings : ScriptableObject
    {
        public List<CanvasBase> Prefabs;
    }
}
