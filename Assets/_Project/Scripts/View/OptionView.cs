using System;

namespace Project.View
{
    public class OptionView : BaseUIView
    {
        public event Action OnBackClicked;

        public override void Initialize()
        {
            base.Initialize();
            RegisterButton("btn-back", () => OnBackClicked?.Invoke());
        }
    }
}
