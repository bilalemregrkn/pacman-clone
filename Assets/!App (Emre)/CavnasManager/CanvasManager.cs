using System.Collections.Generic;
using UnityEngine;

namespace App
{
    public class CanvasManager : MonoBehaviour
    {
        [SerializeField] private CanvasSettings _settings;

        private readonly Dictionary<System.Type, CanvasBase> _canvases = new();

        private void Awake()
        {
            ServiceLocator.Register<CanvasManager>(this);
        }

        public void Show<T>() where T : CanvasBase => GetCanvas<T>()?.Appear();

        public void Hide<T>() where T : CanvasBase => GetCanvas<T>()?.Disappear();

        public T GetCanvas<T>() where T : CanvasBase
        {
            var type = typeof(T);

            if (_canvases.TryGetValue(type, out var existing))
            {
                Debug.Log($"[CanvasManager] GetCanvas<{type.Name}>: returning cached instance");
                return (T)existing;
            }

            if (_settings == null)
            {
                Debug.LogError("[CanvasManager] _settings is null!");
                return null;
            }

            Debug.Log($"[CanvasManager] GetCanvas<{type.Name}>: searching in {_settings.Prefabs.Count} prefabs");

            foreach (var prefab in _settings.Prefabs)
            {
                Debug.Log($"[CanvasManager] checking prefab: {prefab?.name} ({prefab?.GetType().Name})");
                if (prefab is not T) continue;
                var instance = Instantiate(prefab, transform);
                Debug.Log($"[CanvasManager] instantiated: {instance.name}");
                _canvases[type] = instance;
                return (T)instance;
            }

            Debug.LogWarning($"[CanvasManager] No prefab found for {type.Name}");
            return null;
        }
    }
}
