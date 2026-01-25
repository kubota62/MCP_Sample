using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace Project.Core
{
    public static class SceneLoader
    {
        public static async UniTask LoadSceneAsync(SceneName sceneName)
        {
            await SceneManager.LoadSceneAsync(sceneName.ToString()).ToUniTask();
        }
    }
}
