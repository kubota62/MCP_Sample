using Cysharp.Threading.Tasks;
using Project.Core;
using Project.View;
using UnityEngine;

namespace Project.Presenter
{
    public class HomeBootstrapper : Bootstrapper
    {
        [SerializeField] private HomeView _view;

        protected override async UniTask InitializeAsync()
        {
            _view.Initialize();

            _view.OnLevel1Clicked += () => OnTransition(SceneName.GameScene).Forget();
            _view.OnUpgradeClicked += () => Debug.Log("Upgrade Not Implemented Yet");

            await _view.ShowAsync();
        }

        private async UniTaskVoid OnTransition(SceneName nextScene)
        {
            await _view.HideAsync();
            await SceneLoader.LoadSceneAsync(nextScene);
        }
    }
}
