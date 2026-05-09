using System;
using System.Collections.Generic;

namespace App
{
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new();

        public static void Register<T>(T service) => Services[typeof(T)] = service;

        public static T Get<T>()
        {
            if (Services.TryGetValue(typeof(T), out var service))
                return (T)service;

            throw new InvalidOperationException($"Service {typeof(T).Name} is not registered.");
        }

        public static void Clear() => Services.Clear();
    }
}
