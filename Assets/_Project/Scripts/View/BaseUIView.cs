using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

namespace Project.View
{
    [RequireComponent(typeof(UIDocument))]
    public abstract class BaseUIView : MonoBehaviour
    {
        protected UIDocument _document;
        protected VisualElement _root;

        protected virtual void Awake()
        {
            _document = GetComponent<UIDocument>();
            _root = _document.rootVisualElement;
        }

        public virtual void Initialize()
        {
            // 共通の初期化処理
            // スキン（USS）の動的ロードなどをここに実装可能
        }

        public virtual async UniTask ShowAsync()
        {
            gameObject.SetActive(true);
            _root.style.opacity = 0;
            
            // DOTweenでフェードイン
            await DOTween.To(() => _root.style.opacity.value, x => _root.style.opacity = x, 1f, 0.5f)
                .SetEase(Ease.OutQuad)
                .AsyncWaitForCompletion();
        }

        public virtual async UniTask HideAsync()
        {
            await DOTween.To(() => _root.style.opacity.value, x => _root.style.opacity = x, 0f, 0.3f)
                .SetEase(Ease.InQuad)
                .AsyncWaitForCompletion();
                
            gameObject.SetActive(false);
        }

        /// <summary>
        /// ボタンにクリックイベントとアニメーションを登録するヘルパー
        /// </summary>
        protected void RegisterButton(string buttonName, System.Action onClick)
        {
            var btn = _root.Q<Button>(buttonName);
            if (btn != null)
            {
                btn.clicked += onClick;
                // ホバーエフェクトはUSSで制御するが、クリック時のバウンスなどをここで追加可能
            }
            else
            {
                Debug.LogWarning($"Button '{buttonName}' not found in {gameObject.name}");
            }
        }
    }
}
