using AppBase.Core.Services.Theme;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppBase.Services.Settings
{
	/// <summary>
	/// Contains all user-configurable application settings.
	/// </summary>
	public class AppSettings : ObservableObject
	{
		// App Display Name
		private string _appDisplayName = "AppBase";
		/// <summary>
		/// The display name shown in the app title bar and about page.
		/// </summary>
		public string AppDisplayName
		{
			get => _appDisplayName;
			set => SetProperty(ref _appDisplayName, value);
		}

		// Theme Settings
		private ThemeMode _themeMode = ThemeMode.System;
		/// <summary>
		/// The application theme mode preference.
		/// System follows Windows theme, or can be forced to Light/Dark.
		/// </summary>
		public ThemeMode ThemeMode
		{
			get => _themeMode;
			set => SetProperty(ref _themeMode, value);
		}

		private BackdropMode _backdropMode = BackdropMode.Mica;
		/// <summary>
		/// The window backdrop effect preference.
		/// Mica is the default for Windows 11, falls back gracefully on older systems.
		/// </summary>
		public BackdropMode BackdropMode
		{
			get => _backdropMode;
			set => SetProperty(ref _backdropMode, value);
		}

		private bool _useSystemAccentColor = true;
		/// <summary>
		/// Whether to use the Windows system accent color.
		/// When true, accent colors follow Windows personalization settings.
		/// Custom accent color support is planned for future implementation.
		/// </summary>
		public bool UseSystemAccentColor
		{
			get => _useSystemAccentColor;
			set => SetProperty(ref _useSystemAccentColor, value);
		}
	}
}