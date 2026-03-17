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

		//
		private bool _useSystemAccentColor = true;
		/// <summary>
		/// When true, WinUI 3 controls use the Windows system accent color.
		/// When false, CustomAccentColorHex is applied to all accent-colored controls.
		/// </summary>
		public bool UseSystemAccentColor
		{
			get => _useSystemAccentColor;
			set => SetProperty(ref _useSystemAccentColor, value);
		}

		private string _customAccentColorHex = "#0078D4";
		/// <summary>
		/// Persisted accent color as a "#RRGGBB" hex string.
		/// Only applied when UseSystemAccentColor is false.
		/// </summary>
		public string CustomAccentColorHex
		{
			get => _customAccentColorHex;
			set => SetProperty(ref _customAccentColorHex, value);
		}
	}
}