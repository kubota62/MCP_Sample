using Cysharp.Threading.Tasks;
using UnityEngine;
using Project.View;

namespace Project.Core
{
    public abstract class Bootstrapper : MonoBehaviour
    {
        protected virtual void Start()
        {
            // 初期化を呼び出す
            InitializeAsync().Forget();
        }

        protected abstract UniTask InitializeAsync();
    }
}
