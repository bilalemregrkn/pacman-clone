using App;
using Reflex.Attributes;
using UnityEngine;

namespace CMP.Scripts
{
    public class ScoreManager : MonoBehaviour
    {
        [Inject] private ISignalBus _signalBus;

        public int Score { get; private set; }

        private void Start()
        {
            _signalBus.Subscribe<BaitCollectedSignal>(OnBaitCollected);
        }

        private void OnDestroy()
        {
            _signalBus.Unsubscribe<BaitCollectedSignal>(OnBaitCollected);
        }

        public void AddScore(int amount)
        {
            Score += amount;
            _signalBus.Fire(new ScoreChangedSignal(Score));
        }

        private void OnBaitCollected(BaitCollectedSignal signal) => AddScore(signal.Score);
    }
}
