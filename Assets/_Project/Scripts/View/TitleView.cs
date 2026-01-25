using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Project.View
{
    public class TitleView : BaseUIView
    {
        public event Action OnStartClicked;
        public event Action OnOptionClicked;

        public override void Initialize()
        {
            base.Initialize();
            RegisterButton("btn-start", () => OnStartClicked?.Invoke());
            RegisterButton("btn-option", () => OnOptionClicked?.Invoke());
        }
    }
}
