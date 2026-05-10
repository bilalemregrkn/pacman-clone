using System;

namespace App
{
    public interface ISignalBus
    {
        void Subscribe<T>(Action<T> handler);
        void Unsubscribe<T>(Action<T> handler);
        void Fire<T>(T signal);
    }
}
