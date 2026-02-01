using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

namespace Project.View
{
    [RequireComponent(typeof(UIDocument))]
    public abstract class BaseUIView : MonoBehaviour
    {
        [Header("Styles")]
        [SerializeField] protected StyleSheet _standardStyle;
        [SerializeField] protected StyleSheet _alternativeStyle;

        protected UIDocument _document;
        protected VisualElement _root;

        protected virtual void Awake()
        {
            _document = GetComponent<UIDocument>();
            _root = _document.rootVisualElement;
        }

        protected virtual void OnEnable()
        {
            Project.Core.Theme.ThemeManager.OnThemeChanged += ApplyTheme;
        }

        protected virtual void OnDisable()
        {
            Project.Core.Theme.ThemeManager.OnThemeChanged -= ApplyTheme;
        }

        public virtual void Initialize()
        {
            ApplyTheme(Project.Core.Theme.ThemeManager.CurrentTheme);
        }

        protected virtual void ApplyTheme(Project.Core.Theme.ThemeType theme)
        {
            if (this == null || _root == null) return;

            // 既存の動的追加されたスタイルをクリア
            if (_standardStyle != null) _root.styleSheets.Remove(_standardStyle);
            if (_alternativeStyle != null) _root.styleSheets.Remove(_alternativeStyle);

            // 新しいテーマを適用
            var targetStyle = (theme == Project.Core.Theme.ThemeType.Standard) ? _standardStyle : _alternativeStyle;
            if (targetStyle != null)
            {
                _root.styleSheets.Add(targetStyle);
            }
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
