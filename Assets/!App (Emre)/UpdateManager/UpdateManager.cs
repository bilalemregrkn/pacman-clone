using System.Collections.Generic;
using UnityEngine;

namespace App
{
    public class UpdateManager : MonoBehaviour
    {
        private readonly List<IUpdatable> _updatables = new();
        private readonly List<IUpdatable> _pendingRemove = new();

        private void Awake()
        {
            ServiceLocator.Register<UpdateManager>(this);
        }

        public void Register(IUpdatable updatable) => _updatables.Add(updatable);

        public void Unregister(IUpdatable updatable) => _pendingRemove.Add(updatable);

        private void Update()
        {
            for (var i = 0; i < _updatables.Count; i++)
                _updatables[i].Tick();

            for (var i = 0; i < _pendingRemove.Count; i++)
                _updatables.Remove(_pendingRemove[i]);
            _pendingRemove.Clear();
        }
    }
}
