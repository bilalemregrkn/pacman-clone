using System;
using System.Collections.Generic;

namespace App
{
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> _services = new();

        public static void Register<T>(T service) => _services[typeof(T)] = service;

        public static T Get<T>()
        {
            if (_services.TryGetValue(typeof(T), out var service))
                return (T)service;

            throw new InvalidOperationException($"Service {typeof(T).Name} is not registered.");
        }

        public static void Clear() => _services.Clear();
    }
}
