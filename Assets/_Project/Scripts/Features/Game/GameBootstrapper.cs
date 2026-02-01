using Cysharp.Threading.Tasks;
using Project.Core;
using Project.View;
using UnityEngine;

namespace Project.Presenter
{
    public class GameBootstrapper : Bootstrapper
    {
        [SerializeField] private GameHUD _view;

        protected override async UniTask InitializeAsync()
        {
            _view.Initialize();

            // 仮の更新
            _view.UpdateScore(0);
            _view.UpdateWave(1);
            
            // ゲームループ開始（まだ空）
            Debug.Log("Game Loop Started");

            await _view.ShowAsync();
            
            // デバッグ用：3秒後にリザルトへ
            await UniTask.Delay(3000);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LastGameScore = 12345;
            }
            else
            {
                Debug.LogWarning("[GameBootstrapper] GameManager.Instance is null!");
            }
            await SceneLoader.LoadSceneAsync(SceneName.ResultScene);
        }
    }
}
