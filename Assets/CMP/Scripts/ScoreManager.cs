using App;
using UnityEngine;

namespace CMP.Scripts
{
    public class ScoreManager : MonoBehaviour
    {
        public int Score { get; private set; }

        private void Awake()
        {
            ServiceLocator.Register<ScoreManager>(this);
            SignalBus.Instance.Subscribe<BaitCollectedSignal>(OnBaitCollected);
        }

        private void OnDestroy()
        {
            SignalBus.Instance.Unsubscribe<BaitCollectedSignal>(OnBaitCollected);
        }

        private void OnBaitCollected(BaitCollectedSignal _)
        {
            Score++;
            Debug.Log($"[ScoreManager] Score: {Score}");
            SignalBus.Instance.Fire(new ScoreChangedSignal(Score));
        }
    }
}
