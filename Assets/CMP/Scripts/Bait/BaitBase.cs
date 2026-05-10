using App;
using UnityEngine;

namespace CMP.Scripts
{
    public abstract class BaitBase : MonoBehaviour
    {
        protected abstract int GetScore();
        protected virtual string GetSFXKey() => SFXType.BAIT_COLLECT;

        public void Collect()
        {
            gameObject.SetActive(false);
            SignalBus.Instance.Fire(new BaitCollectedSignal(GetScore()));
            OnCollected();
        }

        protected virtual void OnCollected() { }
    }
}
