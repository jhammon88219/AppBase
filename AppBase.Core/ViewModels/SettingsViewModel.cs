using AppBase.Core.Services.Theme;
using AppBase.Services.Settings;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using Windows.UI;

namespace AppBase.ViewModels
{
	public partial class SettingsViewModel : ObservableObject
	{
		private readonly ISettingsService _settingsService;
		private readonly IThemeService _themeService;

		public SettingsViewModel(ISettingsService settingsService, IThemeService themeService)
		{
			_settingsService = settingsService;
			_themeService = themeService;

			// Initialize from current settings
			_selectedThemeIndex = (int)_settingsService.Settings.ThemeMode;
			_selectedBackdropIndex = (int)_settingsService.Settings.BackdropType;
			_useCustomAccentColor = _settingsService.Settings.UseCustomAccentColor;
			_customAccentColor = Color.FromArgb(
				_settingsService.Settings.AccentColorA,
				_settingsService.Settings.AccentColorR,
				_settingsService.Settings.AccentColorG,
				_settingsService.Settings.AccentColorB);
		}

		[ObservableProperty]
		private string _pageTitle = "Settings";

		// Theme Mode
		public List<string> ThemeOptions { get; } = new() { "System", "Light", "Dark" };

		[ObservableProperty]
		private int _selectedThemeIndex;

		partial void OnSelectedThemeIndexChanged(int value)
		{
			ThemeMode mode = (ThemeMode)value;
			_settingsService.Settings.ThemeMode = mode;
			_themeService.CurrentTheme = mode;
		}

		// Backdrop
		public List<string> BackdropOptions { get; } = new() { "None", "Mica", "Mica Alt", "Acrylic" };

		[ObservableProperty]
		private int _selectedBackdropIndex;

		partial void OnSelectedBackdropIndexChanged(int value)
		{
			System.Diagnostics.Debug.WriteLine($"Backdrop index changed to: {value}");
			BackdropType backdrop = (BackdropType)value;
			_settingsService.Settings.BackdropType = backdrop;
			_themeService.CurrentBackdrop = backdrop;
			System.Diagnostics.Debug.WriteLine($"ThemeService.CurrentBackdrop is now: {_themeService.CurrentBackdrop}");
		}

		// Custom Accent Color
		[ObservableProperty]
		private bool _useCustomAccentColor;

		partial void OnUseCustomAccentColorChanged(bool value)
		{
			_settingsService.Settings.UseCustomAccentColor = value;
			_themeService.UseCustomAccentColor = value;
		}

		[ObservableProperty]
		private Color _customAccentColor;

		partial void OnCustomAccentColorChanged(Color value)
		{
			_settingsService.Settings.AccentColorA = value.A;
			_settingsService.Settings.AccentColorR = value.R;
			_settingsService.Settings.AccentColorG = value.G;
			_settingsService.Settings.AccentColorB = value.B;
			_themeService.CustomAccentColor = value;
		}
	}
}
