using UnityEngine.UIElements;

namespace Project.View
{
    public class GameHUD : BaseUIView
    {
        private Label _lblScore;
        private Label _lblWave;

        public override void Initialize()
        {
            base.Initialize();
            _lblScore = _root.Q<Label>("lbl-score");
            _lblWave = _root.Q<Label>("lbl-wave");
        }

        public void UpdateScore(int score)
        {
            if (_lblScore != null) _lblScore.text = $"SCORE: {score}";
        }

        public void UpdateWave(int wave)
        {
            if (_lblWave != null) _lblWave.text = $"WAVE: {wave}";
        }
    }
}
