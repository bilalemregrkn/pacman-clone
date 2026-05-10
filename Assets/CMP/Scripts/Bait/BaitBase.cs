using App;
using UnityEngine;

namespace CMP.Scripts
{
    public abstract class BaitBase : MonoBehaviour
    {
        public void Collect()
        {
            gameObject.SetActive(false);
            SignalBus.Instance.Fire(new BaitCollectedSignal());
            OnCollected();
        }

        protected virtual void OnCollected() { }
    }
}
