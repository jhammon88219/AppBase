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
		private ThemeMode _themeMode = ThemeMode.System;
		private BackdropType _backdropType = BackdropType.Mica;
		private bool _useCustomAccentColor = false;
		private byte _accentColorA = 255;
		private byte _accentColorR = 0;
		private byte _accentColorG = 120;
		private byte _accentColorB = 212;

		/// <summary>
		/// The display name shown in the app title bar and about page.
		/// </summary>
		public string AppDisplayName
		{
			get => _appDisplayName;
			set => SetProperty(ref _appDisplayName, value);
		}

		/// <summary>
		/// The user's preferred theme mode.
		/// </summary>
		public ThemeMode ThemeMode
		{
			get => _themeMode;
			set => SetProperty(ref _themeMode, value);
		}

		/// <summary>
		/// The user's preferred backdrop type.
		/// </summary>
		public BackdropType BackdropType
		{
			get => _backdropType;
			set => SetProperty(ref _backdropType, value);
		}

		/// <summary>
		/// Whether to use a custom accent color instead of the system accent.
		/// </summary>
		public bool UseCustomAccentColor
		{
			get => _useCustomAccentColor;
			set => SetProperty(ref _useCustomAccentColor, value);
		}

		// Store color as ARGB bytes since Windows.UI.Color doesn't serialize well
		public byte AccentColorA
		{
			get => _accentColorA;
			set => SetProperty(ref _accentColorA, value);
		}

		public byte AccentColorR
		{
			get => _accentColorR;
			set => SetProperty(ref _accentColorR, value);
		}

		public byte AccentColorG
		{
			get => _accentColorG;
			set => SetProperty(ref _accentColorG, value);
		}

		public byte AccentColorB
		{
			get => _accentColorB;
			set => SetProperty(ref _accentColorB, value);
		}
	}
}