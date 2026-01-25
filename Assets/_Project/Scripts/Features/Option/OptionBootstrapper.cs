using Cysharp.Threading.Tasks;
using Project.Core;
using Project.View;
using UnityEngine;

namespace Project.Presenter
{
    public class OptionBootstrapper : Bootstrapper
    {
        [SerializeField] private OptionView _view;

        protected override async UniTask InitializeAsync()
        {
            _view.Initialize();

            _view.OnBackClicked += () => SceneLoader.LoadSceneAsync(SceneName.TitleScene).Forget();
            _view.OnThemeSelected += theme => Project.Core.Theme.ThemeManager.CurrentTheme = theme;

            await _view.ShowAsync();
        }
    }
}
