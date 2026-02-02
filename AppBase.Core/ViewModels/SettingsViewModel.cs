using AppBase.Core.Services.Theme;
using AppBase.Services.Settings;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppBase.ViewModels
{
	public partial class SettingsViewModel : ObservableObject
	{
		// Fields
		private readonly ISettingsService _settingsService;
		private readonly INativeThemeService _nativeThemeService;

		// Theme Properties
		/// <summary>
		/// Gets or sets the current theme mode.
		/// Changes are applied immediately via the NativeThemeService.
		/// </summary>
		public ThemeMode ThemeMode
		{
			get => _nativeThemeService.ThemeMode;
			set
			{
				if (_nativeThemeService.ThemeMode != value)
				{
					_nativeThemeService.ThemeMode = value;
					OnPropertyChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets the current backdrop mode.
		/// Changes are applied immediately via the NativeThemeService.
		/// </summary>
		public BackdropMode BackdropMode
		{
			get => _nativeThemeService.BackdropMode;
			set
			{
				if (_nativeThemeService.BackdropMode != value)
				{
					_nativeThemeService.BackdropMode = value;
					OnPropertyChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets whether to use the Windows system accent color.
		/// </summary>
		public bool UseSystemAccentColor
		{
			get => _nativeThemeService.UseSystemAccentColor;
			set
			{
				if (_nativeThemeService.UseSystemAccentColor != value)
				{
					_nativeThemeService.UseSystemAccentColor = value;
					OnPropertyChanged();
				}
			}
		}

		// Platform Capability Properties (read-only)
		/// <summary>
		/// Gets whether Mica backdrop is supported on this system.
		/// </summary>
		public bool IsMicaSupported => _nativeThemeService.IsMicaSupported;
		/// <summary>
		/// Gets whether Acrylic backdrop is supported on this system.
		/// </summary>
		public bool IsAcrylicSupported => _nativeThemeService.IsAcrylicSupported;

		// Constructor
		public SettingsViewModel(ISettingsService settingsService, INativeThemeService nativeThemeService)
		{
			_settingsService = settingsService;
			_nativeThemeService = nativeThemeService;
		}
	}
}
