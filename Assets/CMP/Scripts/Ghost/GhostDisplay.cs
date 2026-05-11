using System.Threading;
using App;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace CMP.Scripts
{
    public class GhostDisplay : MonoBehaviour
    {
        public GameObject NormalFace;
        public GameObject FrightenedFace;

        private SpriteRenderer _body;
        private GhostEyes _eyes;
        private Color _baseColor;
        private CancellationTokenSource _warningCts;

        public void Init(Color baseColor)
        {
            _body = GetComponent<SpriteRenderer>();
            _eyes = GetComponentInChildren<GhostEyes>();
            _baseColor = baseColor;
            _body.color = baseColor;

            SignalBus.Instance.Subscribe<FrightenedModeSignal>(OnFrightened);
            SignalBus.Instance.Subscribe<FrightenedModeWarningSignal>(OnFrightenedWarning);
            SignalBus.Instance.Subscribe<FrightenedModeEndedSignal>(OnFrightenedEnded);
        }

        public void UpdateDisplay(Direction currentDirection)
        {
            _eyes?.SetDirection(currentDirection);
        }

        public void ResetColor()
        {
            StopWarning();
            _body.color = _baseColor;
            NormalFace?.SetActive(true);
            FrightenedFace?.SetActive(false);
        }

        public void Cleanup()
        {
            StopWarning();
            SignalBus.Instance.Unsubscribe<FrightenedModeSignal>(OnFrightened);
            SignalBus.Instance.Unsubscribe<FrightenedModeWarningSignal>(OnFrightenedWarning);
            SignalBus.Instance.Unsubscribe<FrightenedModeEndedSignal>(OnFrightenedEnded);
        }

        private void OnFrightened(FrightenedModeSignal _)
        {
            StopWarning();
            _body.color = AssetDatabase.Instance.GameSettings.FrightenedColor;
            NormalFace?.SetActive(false);
            FrightenedFace?.SetActive(true);
        }

        private void OnFrightenedWarning(FrightenedModeWarningSignal _)
        {
            StopWarning();
            _warningCts = new CancellationTokenSource();
            BlinkWarningAsync(_warningCts.Token).Forget();
        }

        private void OnFrightenedEnded(FrightenedModeEndedSignal _)
        {
            StopWarning();
            _body.color = _baseColor;
            NormalFace?.SetActive(true);
            FrightenedFace?.SetActive(false);
        }

        private void OnDestroy() => StopWarning();

        private void StopWarning()
        {
            if (_warningCts == null) return;
            _warningCts.Cancel();
            _warningCts.Dispose();
            _warningCts = null;
            _body.DOKill();
        }

        private async UniTaskVoid BlinkWarningAsync(CancellationToken ct)
        {
            var frightenedColor = AssetDatabase.Instance.GameSettings.FrightenedColor;
            while (!ct.IsCancellationRequested)
            {
                _body.DOColor(Color.white, 0.1f).SetEase(Ease.Linear);
                await UniTask.WaitForSeconds(0.2f, cancellationToken: ct);
                _body.DOColor(frightenedColor, 0.1f).SetEase(Ease.Linear);
                await UniTask.WaitForSeconds(0.2f, cancellationToken: ct);
            }
        }
    }
}
