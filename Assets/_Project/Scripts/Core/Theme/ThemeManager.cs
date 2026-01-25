using System;
using UnityEngine;

namespace Project.Core.Theme
{
    public static class ThemeManager
    {
        private const string ThemeKey = "SelectedTheme";
        
        public static event Action<ThemeType> OnThemeChanged;

        private static ThemeType _currentTheme = ThemeType.Standard;
        public static ThemeType CurrentTheme
        {
            get => _currentTheme;
            set
            {
                if (_currentTheme == value) return;
                _currentTheme = value;
                PlayerPrefs.SetInt(ThemeKey, (int)value);
                PlayerPrefs.Save();
                OnThemeChanged?.Invoke(_currentTheme);
            }
        }

        static ThemeManager()
        {
            _currentTheme = (ThemeType)PlayerPrefs.GetInt(ThemeKey, (int)ThemeType.Standard);
        }
    }
}
