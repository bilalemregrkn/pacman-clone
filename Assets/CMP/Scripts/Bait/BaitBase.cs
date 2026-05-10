using App;
using UnityEngine;

namespace CMP.Scripts
{
    public abstract class BaitBase : MonoBehaviour
    {
        protected abstract int GetScore();

        public void Collect()
        {
            gameObject.SetActive(false);
            ServiceLocator.Get<SFXManager>()?.Play(GetSFXKey());
            SignalBus.Instance.Fire(new BaitCollectedSignal(GetScore()));
            OnCollected();
        }

        protected virtual string GetSFXKey() => SFXType.BAIT_COLLECT;

        protected virtual void OnCollected() { }
    }
}
