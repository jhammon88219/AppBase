using AppBase.Core.Services.Theme;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppBase.Services.Settings
{
	/// <summary>
	/// Contains all user-configurable application settings.
	/// </summary>
	public class AppSettings : ObservableObject
	{
		private string _appDisplayName = "AppBase";
		public string AppDisplayName
		{
			get => _appDisplayName;
			set => SetProperty(ref _appDisplayName, value);
		}

		private ThemeMode _themeMode = ThemeMode.System;
		public ThemeMode ThemeMode
		{
			get => _themeMode;
			set => SetProperty(ref _themeMode, value);
		}

		private BackdropMode _backdropMode = BackdropMode.Mica;
		public BackdropMode BackdropMode
		{
			get => _backdropMode;
			set => SetProperty(ref _backdropMode, value);
		}

		private bool _useSystemAccentColor = true;
		public bool UseSystemAccentColor
		{
			get => _useSystemAccentColor;
			set => SetProperty(ref _useSystemAccentColor, value);
		}

		private string _customAccentColorHex = "#0078D4";
		public string CustomAccentColorHex
		{
			get => _customAccentColorHex;
			set => SetProperty(ref _customAccentColorHex, value);
		}




		// Step 3. Added these...
		private string _theoryThemeBackgroundColorHex = "#1A1A2E";
		public string TheoryThemeBackgroundColorHex
		{
			get => _theoryThemeBackgroundColorHex;
			set => SetProperty(ref _theoryThemeBackgroundColorHex, value);
		}

		private HarmonyMode _theoryThemeHarmonyMode = HarmonyMode.Complementary;
		public HarmonyMode TheoryThemeHarmonyMode
		{
			get => _theoryThemeHarmonyMode;
			set => SetProperty(ref _theoryThemeHarmonyMode, value);
		}
	}
}