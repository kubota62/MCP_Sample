using System;

namespace Project.View
{
    public class HomeView : BaseUIView
    {
        public event Action OnLevel1Clicked;
        public event Action OnUpgradeClicked;

        public override void Initialize()
        {
            base.Initialize();
            RegisterButton("btn-level1", () => OnLevel1Clicked?.Invoke());
            RegisterButton("btn-upgrade", () => OnUpgradeClicked?.Invoke());
        }
    }
}
