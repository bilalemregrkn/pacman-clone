using App;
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
            NormalFace?.SetActive(true);
            FrightenedFace?.SetActive(false);
        }

        public void Cleanup()
        {
            SignalBus.Instance.Unsubscribe<FrightenedModeSignal>(OnFrightened);
            SignalBus.Instance.Unsubscribe<FrightenedModeEndedSignal>(OnFrightenedEnded);
        }

        private void OnFrightened(FrightenedModeSignal _)
        {
            _body.color = AssetDatabase.Instance.GameSettings.FrightenedColor;
            NormalFace?.SetActive(false);
            FrightenedFace?.SetActive(true);
        }

        private void OnFrightenedEnded(FrightenedModeEndedSignal _)
        {
            _body.color = _baseColor;
            NormalFace?.SetActive(true);
            FrightenedFace?.SetActive(false);
        }
    }
}
