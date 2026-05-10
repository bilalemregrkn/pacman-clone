using App;
using UnityEngine;

namespace CMP.Scripts
{
    public class BaitPower : BaitBase, IUpdatable
    {
        [SerializeField] private float _blinkInterval = 0.3f;

        private SpriteRenderer _spriteRenderer;
        private float _timer;

        private void Start()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            ServiceLocator.Get<UpdateManager>().Register(this);
        }

        public void Tick()
        {
            _timer += Time.deltaTime;
            if (_timer >= _blinkInterval)
            {
                _timer = 0f;
                _spriteRenderer.enabled = !_spriteRenderer.enabled;
            }
        }

        protected override int GetScore() => AssetDatabase.Instance.GameSettings.PowerBaitScore;

        protected override string GetSFXKey() => SFXType.POWERBAIT;

        protected override void OnCollected()
        {
            SignalBus.Instance.Fire(new FrightenedModeSignal());
        }
    }
}
