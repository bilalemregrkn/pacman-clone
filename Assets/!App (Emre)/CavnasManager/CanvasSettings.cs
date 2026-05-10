using System.Collections.Generic;
using UnityEngine;

namespace App
{
    [CreateAssetMenu(fileName = "CanvasSettings", menuName = "PacMan/Canvas Settings")]
    public class CanvasSettings : ScriptableObject
    {
        public List<CanvasBase> Prefabs;
    }
}
