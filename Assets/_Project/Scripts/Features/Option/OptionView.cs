using System;

namespace Project.View
{
    public class OptionView : BaseUIView
    {
        public event Action OnBackClicked;
        public event Action<Project.Core.Theme.ThemeType> OnThemeSelected;

        public override void Initialize()
        {
            base.Initialize();
            RegisterButton("btn-back", () => OnBackClicked?.Invoke());
            RegisterButton("btn-theme-standard", () => OnThemeSelected?.Invoke(Project.Core.Theme.ThemeType.Standard));
            RegisterButton("btn-theme-alt", () => OnThemeSelected?.Invoke(Project.Core.Theme.ThemeType.Alternative));
        }
    }
}
