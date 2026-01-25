using System;
using UnityEngine.UIElements;

namespace Project.View
{
    public class ResultView : BaseUIView
    {
        public event Action OnRetryClicked;
        public event Action OnHomeClicked;
        
        private Label _lblFinalScore;

        public override void Initialize()
        {
            base.Initialize();
            RegisterButton("btn-retry", () => OnRetryClicked?.Invoke());
            RegisterButton("btn-home", () => OnHomeClicked?.Invoke());
            _lblFinalScore = _root.Q<Label>("lbl-final-score");
        }

        public void SetScore(int score)
        {
            if (_lblFinalScore != null) _lblFinalScore.text = $"SCORE: {score}";
        }
    }
}
