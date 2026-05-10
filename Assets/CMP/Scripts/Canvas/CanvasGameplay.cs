using App;
using CMP.Scripts;
using TMPro;
using UnityEngine;

namespace  CMP.Canvas
{
    public class CanvasGameplay : CanvasBase
    {
        [SerializeField] private TMP_Text _scoreText;

        protected override void OnAppear()
        {
            SignalBus.Instance.Subscribe<ScoreChangedSignal>(OnScoreChanged);
            UpdateScore(0);
        }

        protected override void OnDisappear()
        {
            SignalBus.Instance.Unsubscribe<ScoreChangedSignal>(OnScoreChanged);
        }

        private void OnScoreChanged(ScoreChangedSignal signal) => UpdateScore(signal.Score);

        private void UpdateScore(int score)
        {
            if (_scoreText != null)
                _scoreText.text = score.ToString();
        }
    }
}
