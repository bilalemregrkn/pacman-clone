using UnityEngine;

namespace CMP.Scripts
{
    public abstract class BaitBase : MonoBehaviour
    {
        public abstract int GetScore();
        public virtual string GetSFXKey() => App.SFXType.BAIT_COLLECT;
        public virtual bool TriggersFrightened => false;

        public void Collect()
        {
            gameObject.SetActive(false);
            OnCollected();
        }

        protected virtual void OnCollected() { }
    }
}
