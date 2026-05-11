using System.Collections.Generic;
using UnityEngine;

namespace App
{
    public class UpdateManager : MonoBehaviour, IUpdateManager
    {
        public static UpdateManager Instance { get; private set; }

        private readonly List<IUpdatable> _updatables = new();
        private readonly HashSet<IUpdatable> _pendingAdd = new();
        private readonly HashSet<IUpdatable> _pendingRemove = new();

        private void Awake() => Instance = this;

        public void Register(IUpdatable updatable) => _pendingAdd.Add(updatable);

        public void Unregister(IUpdatable updatable) => _pendingRemove.Add(updatable);

        private void Update()
        {
            foreach (var item in _pendingAdd)
                _updatables.Add(item);
            _pendingAdd.Clear();

            for (var i = 0; i < _updatables.Count; i++)
                _updatables[i].Tick();

            if (_pendingRemove.Count > 0)
            {
                _updatables.RemoveAll(u => _pendingRemove.Contains(u));
                _pendingRemove.Clear();
            }
        }
    }
}
