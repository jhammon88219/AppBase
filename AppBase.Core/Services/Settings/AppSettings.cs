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
	}
}