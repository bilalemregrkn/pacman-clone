using UnityEngine;

namespace CMP.Scripts.UI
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
            OnDisappear();
            gameObject.SetActive(false);
        }

        protected virtual void OnAppear() { }
        protected virtual void OnDisappear() { }
    }
}
