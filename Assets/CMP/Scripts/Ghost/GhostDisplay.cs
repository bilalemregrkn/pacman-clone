using App;
using UnityEngine;

namespace CMP.Scripts
{
    public class GhostDisplay : MonoBehaviour
    {
        private SpriteRenderer _body;
        private GhostEyes _eyes;
        private Color _baseColor;

        public void Init(Color baseColor)
        {
            _body = GetComponent<SpriteRenderer>();
            _eyes = GetComponentInChildren<GhostEyes>();
            _baseColor = baseColor;
            _body.color = baseColor;

            SignalBus.Instance.Subscribe<FrightenedModeSignal>(OnFrightened);
            SignalBus.Instance.Subscribe<FrightenedModeEndedSignal>(OnFrightenedEnded);
        }

        public void UpdateDisplay(Direction currentDirection)
        {
            _eyes?.SetDirection(currentDirection);
        }

        public void ResetColor()
        {
            _body.color = _baseColor;
        }

        public void Cleanup()
        {
            SignalBus.Instance.Unsubscribe<FrightenedModeSignal>(OnFrightened);
            SignalBus.Instance.Unsubscribe<FrightenedModeEndedSignal>(OnFrightenedEnded);
        }

        private void OnFrightened(FrightenedModeSignal _) =>
            _body.color = AssetDatabase.Instance.GameSettings.FrightenedColor;

        private void OnFrightenedEnded(FrightenedModeEndedSignal _) =>
            _body.color = _baseColor;
    }
}
