using Cysharp.Threading.Tasks;
using Project.Core;
using Project.View;
using Project.Puzzle.Presenter;
using UnityEngine;

namespace Project.Presenter
{
    public class GameBootstrapper : Bootstrapper
    {
        [SerializeField] private GameHUD _view;

        protected override async UniTask InitializeAsync()
        {
            if (_view == null)
            {
                Debug.LogError("GameHUD is not assigned in the inspector!");
                return;
            }

            _view.Initialize();

            // パズルの起動
            var presenter = gameObject.AddComponent<PuzzlePresenter>();
            await presenter.Initialize(_view);
            
            _view.UpdateScore(0);
            _view.UpdateWave(1);
            
            Debug.Log("Game Started with UI Puzzle System");

            await _view.ShowAsync();
        }
    }
}
