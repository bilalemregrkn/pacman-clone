using App;
using DG.Tweening;
using UnityEngine;

namespace CMP.Scripts
{
    public class BaitPower : BaitBase
    {
        [SerializeField] private float _blinkInterval = 0.3f;

        private SpriteRenderer _spriteRenderer;
        private Sequence _blinkSequence;

        private void Start()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _blinkSequence = DOTween.Sequence()
                .AppendCallback(() => _spriteRenderer.enabled = false)
                .AppendInterval(_blinkInterval)
                .AppendCallback(() => _spriteRenderer.enabled = true)
                .AppendInterval(_blinkInterval)
                .SetLoops(-1);
        }

        public override int GetScore() => AssetDatabase.Instance.GameSettings.PowerBaitScore;
        public override string GetSFXKey() => SFXType.POWERBAIT;

        public override bool TriggersFrightened => true;

        protected override void OnCollected() => _blinkSequence?.Kill();

        private void OnDisable() => _blinkSequence?.Kill();
        private void OnDestroy() => _blinkSequence?.Kill();
    }
}
