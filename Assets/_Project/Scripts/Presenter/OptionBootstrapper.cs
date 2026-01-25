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

            // タイトルに戻る（本当は前のシーンに戻る履歴管理が必要だが、一旦タイトルへ）
            _view.OnBackClicked += () => SceneLoader.LoadSceneAsync(SceneName.TitleScene).Forget();

            await _view.ShowAsync();
        }
    }
}
