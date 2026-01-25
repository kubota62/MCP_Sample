using Cysharp.Threading.Tasks;
using Project.Core;
using Project.View;
using UnityEngine;

namespace Project.Presenter
{
    public class TitleBootstrapper : Bootstrapper
    {
        [SerializeField] private TitleView _view;

        protected override async UniTask InitializeAsync()
        {
            _view.Initialize();

            _view.OnStartClicked += () => OnTransition(SceneName.HomeScene).Forget();
            _view.OnOptionClicked += () => OnTransition(SceneName.OptionScene).Forget();

            await _view.ShowAsync();
        }

        private async UniTaskVoid OnTransition(SceneName nextScene)
        {
            await _view.HideAsync();
            await SceneLoader.LoadSceneAsync(nextScene);
        }
    }
}
