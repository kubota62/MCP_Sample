using Cysharp.Threading.Tasks;
using Project.Core;
using Project.View;
using UnityEngine;

namespace Project.Presenter
{
    public class ResultBootstrapper : Bootstrapper
    {
        [SerializeField] private ResultView _view;

        protected override async UniTask InitializeAsync()
        {
            _view.Initialize();

            // スコア表示
            int score = GameManager.Instance != null ? GameManager.Instance.LastGameScore : 0;
            _view.SetScore(score);

            _view.OnRetryClicked += () => SceneLoader.LoadSceneAsync(SceneName.GameScene).Forget();
            _view.OnHomeClicked += () => SceneLoader.LoadSceneAsync(SceneName.HomeScene).Forget();

            await _view.ShowAsync();
        }
    }
}
