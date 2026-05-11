using System.Collections.Generic;
using UnityEngine;

namespace App
{
    public class UpdateManager : MonoBehaviour, IUpdateManager
    {
        public static UpdateManager Instance { get; private set; }

        private readonly List<IUpdatable> _updatables = new();
        private readonly List<IUpdatable> _pendingAdd = new();
        private readonly List<IUpdatable> _pendingRemove = new();

        private void Awake() => Instance = this;

        public void Register(IUpdatable updatable) => _pendingAdd.Add(updatable);

        public void Unregister(IUpdatable updatable) => _pendingRemove.Add(updatable);

        private void Update()
        {
            for (var i = 0; i < _pendingAdd.Count; i++)
                _updatables.Add(_pendingAdd[i]);
            _pendingAdd.Clear();

            for (var i = 0; i < _updatables.Count; i++)
                _updatables[i].Tick();

            for (var i = 0; i < _pendingRemove.Count; i++)
                _updatables.Remove(_pendingRemove[i]);
            _pendingRemove.Clear();
        }
    }
}
