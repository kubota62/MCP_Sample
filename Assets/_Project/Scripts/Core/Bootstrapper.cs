using Cysharp.Threading.Tasks;
using UnityEngine;
using Project.View;

namespace Project.Core
{
    public abstract class Bootstrapper : MonoBehaviour
    {
        [Header("Scene Colors")]
        [SerializeField] private Color _standardBackgroundColor = Color.black;
        [SerializeField] private Color _altBackgroundColor = new Color(0.1f, 0.05f, 0.15f);

        protected virtual void Start()
        {
            ApplyThemeSettings(Project.Core.Theme.ThemeManager.CurrentTheme);
            // 初期化を呼び出す
            InitializeAsync().Forget();
        }

        protected virtual void OnEnable()
        {
            Project.Core.Theme.ThemeManager.OnThemeChanged += ApplyThemeSettings;
        }

        protected virtual void OnDisable()
        {
            Project.Core.Theme.ThemeManager.OnThemeChanged -= ApplyThemeSettings;
        }

        private void ApplyThemeSettings(Project.Core.Theme.ThemeType theme)
        {
            if (Camera.main != null)
            {
                Camera.main.backgroundColor = (theme == Project.Core.Theme.ThemeType.Standard) ? _standardBackgroundColor : _altBackgroundColor;
                Camera.main.clearFlags = CameraClearFlags.SolidColor;
            }
        }

        protected abstract UniTask InitializeAsync();
    }
}
