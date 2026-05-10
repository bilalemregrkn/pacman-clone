using System.Collections.Generic;
using UnityEngine;

namespace CMP.Scripts.UI
{
    [CreateAssetMenu(fileName = "CanvasSettings", menuName = "PacMan/Canvas Settings")]
    public class CanvasSettings : ScriptableObject
    {
        public List<CanvasBase> Canvases;
    }
}
