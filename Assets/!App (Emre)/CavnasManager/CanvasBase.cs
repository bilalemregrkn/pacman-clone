using UnityEngine;

namespace App
{
    public abstract class CanvasBase : MonoBehaviour
    {
        public void Appear()
        {
            gameObject.SetActive(true);
            OnAppear();
        }

        public void Disappear()
        {
            gameObject.SetActive(false);
            OnDisappear();
        }

        protected virtual void OnAppear() { }
        protected virtual void OnDisappear() { }
    }
}
