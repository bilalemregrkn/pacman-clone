using App;
using CMP.Scripts;
using Reflex.Attributes;
using TMPro;
using UnityEngine;

namespace CMP.Canvas
{
    public class CanvasGameplay : CanvasBase
    {
        [SerializeField] private TMP_Text _scoreText;

        [Inject] private ISignalBus _signalBus;

        protected override void OnAppear()
        {
            _signalBus.Subscribe<ScoreChangedSignal>(OnScoreChanged);
            UpdateScore(0);
        }

        protected override void OnDisappear()
        {
            _signalBus.Unsubscribe<ScoreChangedSignal>(OnScoreChanged);
        }

        private void OnScoreChanged(ScoreChangedSignal signal) => UpdateScore(signal.Score);

        private void UpdateScore(int score)
        {
            if (_scoreText != null)
                _scoreText.text = score.ToString();
        }
    }
}
