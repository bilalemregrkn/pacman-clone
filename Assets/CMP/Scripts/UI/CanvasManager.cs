using App;
using UnityEngine;

namespace CMP.Scripts.UI
{
    public class CanvasManager : MonoBehaviour
    {
        [SerializeField] private CanvasSettings _settings;

        private void Awake()
        {
            ServiceLocator.Register<CanvasManager>(this);
        }

        public void Show<T>() where T : CanvasBase => GetCanvas<T>()?.Appear();

        public void Hide<T>() where T : CanvasBase => GetCanvas<T>()?.Disappear();

        private T GetCanvas<T>() where T : CanvasBase
        {
            foreach (var canvas in _settings.Canvases)
                if (canvas is T match) return match;
            return null;
        }
    }
}
