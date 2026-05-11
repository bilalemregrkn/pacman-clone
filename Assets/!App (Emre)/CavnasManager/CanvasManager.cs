using System.Collections.Generic;
using Reflex.Attributes;
using Reflex.Core;
using Reflex.Injectors;
using UnityEngine;

namespace App
{
    public class CanvasManager : MonoBehaviour, ICanvasManager
    {
        [SerializeField] private CanvasSettings _settings;

        [Inject] private Container _container;

        private readonly Dictionary<System.Type, CanvasBase> _canvases = new();

        public void Show<T>() where T : CanvasBase => GetCanvas<T>()?.Appear();

        public void Hide<T>() where T : CanvasBase => GetCanvas<T>()?.Disappear();

        public T GetCanvas<T>() where T : CanvasBase
        {
            var type = typeof(T);

            if (_canvases.TryGetValue(type, out var existing))
                return (T)existing;

            if (_settings == null)
            {
                Debug.LogError("[CanvasManager] _settings is null!");
                return null;
            }

            foreach (var prefab in _settings.Prefabs)
            {
                if (prefab is not T) continue;
                var instance = Instantiate(prefab, transform);
                GameObjectInjector.InjectRecursive(instance.gameObject, _container);
                _canvases[type] = instance;
                return (T)instance;
            }

            Debug.LogWarning($"[CanvasManager] No prefab found for {type.Name}");
            return null;
        }
    }
}
