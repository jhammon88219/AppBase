//using AppBase.Core.Services.Theme;
//using AppBase.Services.Settings;
//using CommunityToolkit.Mvvm.ComponentModel;
//using Windows.UI;

//namespace AppBase.ViewModels
//{
//	public partial class SettingsViewModel : ObservableObject
//	{
//		// Fields
//		private readonly ISettingsService _settingsService;
//		private readonly INativeThemeService _nativeThemeService;

//		// Theme Properties
//		/// <summary>
//		/// Gets or sets the current theme mode.
//		/// Changes are applied immediately via the NativeThemeService.
//		/// </summary>
//		public ThemeMode ThemeMode
//		{
//			get => _nativeThemeService.ThemeMode;
//			set
//			{
//				if (_nativeThemeService.ThemeMode != value)
//				{
//					_nativeThemeService.ThemeMode = value;
//					OnPropertyChanged();
//				}
//			}
//		}
//		/// <summary>
//		/// Gets or sets the current backdrop mode.
//		/// Changes are applied immediately via the NativeThemeService.
//		/// </summary>
//		public BackdropMode BackdropMode
//		{
//			get => _nativeThemeService.BackdropMode;
//			set
//			{
//				if (_nativeThemeService.BackdropMode != value)
//				{
//					_nativeThemeService.BackdropMode = value;
//					OnPropertyChanged();
//				}
//			}
//		}

//		/// <summary>
//		/// Gets or sets whether to use the Windows system accent color.
//		/// </summary>
//		//public bool UseSystemAccentColor
//		//{
//		//	get => _nativeThemeService.UseSystemAccentColor;
//		//	set
//		//	{
//		//		if (_nativeThemeService.UseSystemAccentColor != value)
//		//		{
//		//			_nativeThemeService.UseSystemAccentColor = value;
//		//			OnPropertyChanged();
//		//		}
//		//	}
//		//}

//		/// <summary>
//		/// Gets or sets whether System theme mode is selected.
//		/// </summary>
//		public bool IsSystemTheme
//		{
//			get => _nativeThemeService.ThemeMode == ThemeMode.System;
//			set
//			{
//				if (value && _nativeThemeService.ThemeMode != ThemeMode.System)
//				{
//					_nativeThemeService.ThemeMode = ThemeMode.System;
//					NotifyThemePropertiesChanged();
//				}
//			}
//		}
//		/// <summary>
//		/// Gets or sets whether Light theme mode is selected.
//		/// </summary>
//		public bool IsLightTheme
//		{
//			get => _nativeThemeService.ThemeMode == ThemeMode.Light;
//			set
//			{
//				if (value && _nativeThemeService.ThemeMode != ThemeMode.Light)
//				{
//					_nativeThemeService.ThemeMode = ThemeMode.Light;
//					NotifyThemePropertiesChanged();
//				}
//			}
//		}
//		/// <summary>
//		/// Gets or sets whether Dark theme mode is selected.
//		/// </summary>
//		public bool IsDarkTheme
//		{
//			get => _nativeThemeService.ThemeMode == ThemeMode.Dark;
//			set
//			{
//				if (value && _nativeThemeService.ThemeMode != ThemeMode.Dark)
//				{
//					_nativeThemeService.ThemeMode = ThemeMode.Dark;
//					NotifyThemePropertiesChanged();
//				}
//			}
//		}

//		// Backdrop Properties
//		/// <summary>
//		/// Gets or sets whether Mica backdrop is selected.
//		/// </summary>
//		public bool IsMicaBackdrop
//		{
//			get => _nativeThemeService.BackdropMode == BackdropMode.Mica;
//			set
//			{
//				if (value && _nativeThemeService.BackdropMode != BackdropMode.Mica)
//				{
//					_nativeThemeService.BackdropMode = BackdropMode.Mica;
//					NotifyBackdropPropertiesChanged();
//				}
//			}
//		}
//		/// <summary>
//		/// Gets or sets whether Mica Alt backdrop is selected.
//		/// </summary>
//		public bool IsMicaAltBackdrop
//		{
//			get => _nativeThemeService.BackdropMode == BackdropMode.MicaAlt;
//			set
//			{
//				if (value && _nativeThemeService.BackdropMode != BackdropMode.MicaAlt)
//				{
//					_nativeThemeService.BackdropMode = BackdropMode.MicaAlt;
//					NotifyBackdropPropertiesChanged();
//				}
//			}
//		}
//		/// <summary>
//		/// Gets or sets whether Acrylic backdrop is selected.
//		/// </summary>
//		public bool IsAcrylicBackdrop
//		{
//			get => _nativeThemeService.BackdropMode == BackdropMode.Acrylic;
//			set
//			{
//				if (value && _nativeThemeService.BackdropMode != BackdropMode.Acrylic)
//				{
//					_nativeThemeService.BackdropMode = BackdropMode.Acrylic;
//					NotifyBackdropPropertiesChanged();
//				}
//			}
//		}
//		/// <summary>
//		/// Gets or sets whether no backdrop (solid color) is selected.
//		/// </summary>
//		public bool IsNoneBackdrop
//		{
//			get => _nativeThemeService.BackdropMode == BackdropMode.None;
//			set
//			{
//				if (value && _nativeThemeService.BackdropMode != BackdropMode.None)
//				{
//					_nativeThemeService.BackdropMode = BackdropMode.None;
//					NotifyBackdropPropertiesChanged();
//				}
//			}
//		}

//		// New properties
//		public bool IsCustomAccentColorVisible => !UseSystemAccentColor;
//		public Color CustomAccentColor
//		{
//			get => _nativeThemeService.CustomAccentColor;
//			set
//			{
//				if (!_nativeThemeService.CustomAccentColor.Equals(value))
//				{
//					_nativeThemeService.CustomAccentColor = value;
//					OnPropertyChanged();
//				}
//			}
//		}

//		// Platform Capability Properties (read-only)
//		/// <summary>
//		/// Gets whether Mica backdrop is supported on this system.
//		/// </summary>
//		public bool IsMicaSupported => _nativeThemeService.IsMicaSupported;
//		/// <summary>
//		/// Gets whether Acrylic backdrop is supported on this system.
//		/// </summary>
//		public bool IsAcrylicSupported => _nativeThemeService.IsAcrylicSupported;
//		/// <summary>
//		/// Gets a message describing backdrop support on this system.
//		/// </summary>
//		public string BackdropSupportMessage
//		{
//			get
//			{
//				if (IsMicaSupported && IsAcrylicSupported)
//				{
//					return "All backdrop effects are supported on this system.";
//				}
//				else if (IsAcrylicSupported)
//				{
//					return "Mica requires Windows 11. Acrylic is available.";
//				}
//				else
//				{
//					return "Backdrop effects are not supported on this system.";
//				}
//			}
//		}

//		// Accent Color Properties
//		/// <summary>
//		/// Gets or sets whether to use the Windows system accent color.
//		/// </summary>
//		public bool UseSystemAccentColor
//		{
//			get => _nativeThemeService.UseSystemAccentColor;
//			set
//			{
//				if (_nativeThemeService.UseSystemAccentColor != value)
//				{
//					_nativeThemeService.UseSystemAccentColor = value;
//					OnPropertyChanged();
//					OnPropertyChanged(nameof(IsCustomAccentColorVisible));
//				}
//			}
//		}

//		// Constructor
//		public SettingsViewModel(ISettingsService settingsService,
//			                     INativeThemeService nativeThemeService)
//		{
//			_settingsService = settingsService;
//			_nativeThemeService = nativeThemeService;
//		}

//		// Private Helpers
//		/// <summary>
//		/// Notifies that all theme-related properties have changed.
//		/// Required because changing one RadioButton affects the others.
//		/// </summary>
//		private void NotifyThemePropertiesChanged()
//		{
//			OnPropertyChanged(nameof(IsSystemTheme));
//			OnPropertyChanged(nameof(IsLightTheme));
//			OnPropertyChanged(nameof(IsDarkTheme));
//		}

//		/// <summary>
//		/// Notifies that all backdrop-related properties have changed.
//		/// Required because changing one RadioButton affects the others.
//		/// </summary>
//		private void NotifyBackdropPropertiesChanged()
//		{
//			OnPropertyChanged(nameof(IsMicaBackdrop));
//			OnPropertyChanged(nameof(IsMicaAltBackdrop));
//			OnPropertyChanged(nameof(IsAcrylicBackdrop));
//			OnPropertyChanged(nameof(IsNoneBackdrop));
//		}
//	}
//}

using AppBase.Core.Services.Theme;
using AppBase.Services.Settings;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml;
using Windows.UI;

namespace AppBase.ViewModels
{
	public partial class SettingsViewModel : ObservableObject
	{
		// Fields
		private readonly ISettingsService _settingsService;
		private readonly INativeThemeService _nativeThemeService;
		private readonly IAccentColorService _accentColorService;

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
		/// Gets or sets whether System theme mode is selected.
		/// </summary>
		public bool IsSystemTheme
		{
			get => _nativeThemeService.ThemeMode == ThemeMode.System;
			set
			{
				if (value && _nativeThemeService.ThemeMode != ThemeMode.System)
				{
					_nativeThemeService.ThemeMode = ThemeMode.System;
					NotifyThemePropertiesChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets whether Light theme mode is selected.
		/// </summary>
		public bool IsLightTheme
		{
			get => _nativeThemeService.ThemeMode == ThemeMode.Light;
			set
			{
				if (value && _nativeThemeService.ThemeMode != ThemeMode.Light)
				{
					_nativeThemeService.ThemeMode = ThemeMode.Light;
					NotifyThemePropertiesChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets whether Dark theme mode is selected.
		/// </summary>
		public bool IsDarkTheme
		{
			get => _nativeThemeService.ThemeMode == ThemeMode.Dark;
			set
			{
				if (value && _nativeThemeService.ThemeMode != ThemeMode.Dark)
				{
					_nativeThemeService.ThemeMode = ThemeMode.Dark;
					NotifyThemePropertiesChanged();
				}
			}
		}

		// Backdrop Properties
		/// <summary>
		/// Gets or sets whether Mica backdrop is selected.
		/// </summary>
		public bool IsMicaBackdrop
		{
			get => _nativeThemeService.BackdropMode == BackdropMode.Mica;
			set
			{
				if (value && _nativeThemeService.BackdropMode != BackdropMode.Mica)
				{
					_nativeThemeService.BackdropMode = BackdropMode.Mica;
					NotifyBackdropPropertiesChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets whether Mica Alt backdrop is selected.
		/// </summary>
		public bool IsMicaAltBackdrop
		{
			get => _nativeThemeService.BackdropMode == BackdropMode.MicaAlt;
			set
			{
				if (value && _nativeThemeService.BackdropMode != BackdropMode.MicaAlt)
				{
					_nativeThemeService.BackdropMode = BackdropMode.MicaAlt;
					NotifyBackdropPropertiesChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets whether Acrylic backdrop is selected.
		/// </summary>
		public bool IsAcrylicBackdrop
		{
			get => _nativeThemeService.BackdropMode == BackdropMode.Acrylic;
			set
			{
				if (value && _nativeThemeService.BackdropMode != BackdropMode.Acrylic)
				{
					_nativeThemeService.BackdropMode = BackdropMode.Acrylic;
					NotifyBackdropPropertiesChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets whether no backdrop (solid color) is selected.
		/// </summary>
		public bool IsNoneBackdrop
		{
			get => _nativeThemeService.BackdropMode == BackdropMode.None;
			set
			{
				if (value && _nativeThemeService.BackdropMode != BackdropMode.None)
				{
					_nativeThemeService.BackdropMode = BackdropMode.None;
					NotifyBackdropPropertiesChanged();
				}
			}
		}

		//
		// Accent Color Properties
		/// <summary>
		/// Gets or sets whether to use the Windows system accent color.
		/// When false, CustomAccentColor is applied to all WinUI 3 controls.
		/// </summary>
		public bool UseSystemAccentColor
		{
			get => _accentColorService.UseSystemAccentColor;
			set
			{
				if (_accentColorService.UseSystemAccentColor != value)
				{
					_accentColorService.UseSystemAccentColor = value;
					NotifyAccentPropertiesChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets the custom accent color used when UseSystemAccentColor is false.
		/// Bound to the ColorPicker in SettingsPage.
		/// </summary>
		public Color CustomAccentColor
		{
			get => _accentColorService.CustomAccentColor;
			set
			{
				if (!_accentColorService.CustomAccentColor.Equals(value))
				{
					_accentColorService.CustomAccentColor = value;
					OnPropertyChanged();
				}
			}
		}
		/// <summary>
		/// Controls visibility of the custom color picker section.
		/// Collapses when using the system accent color.
		/// </summary>
		public Visibility CustomAccentColorVisibility =>
			UseSystemAccentColor ? Visibility.Collapsed : Visibility.Visible;


		// Platform Capability Properties (read-only)
		/// <summary>
		/// Gets whether Mica backdrop is supported on this system.
		/// </summary>
		public bool IsMicaSupported => _nativeThemeService.IsMicaSupported;
		/// <summary>
		/// Gets whether Acrylic backdrop is supported on this system.
		/// </summary>
		public bool IsAcrylicSupported => _nativeThemeService.IsAcrylicSupported;
		/// <summary>
		/// Gets a message describing backdrop support on this system.
		/// </summary>
		public string BackdropSupportMessage
		{
			get
			{
				if (IsMicaSupported && IsAcrylicSupported)
				{
					return "All backdrop effects are supported on this system.";
				}
				else if (IsAcrylicSupported)
				{
					return "Mica requires Windows 11. Acrylic is available.";
				}
				else
				{
					return "Backdrop effects are not supported on this system.";
				}
			}
		}

		// Constructor
		public SettingsViewModel(ISettingsService settingsService,
								 INativeThemeService nativeThemeService,
								 IAccentColorService accentColorService)
		{
			_settingsService = settingsService;
			_nativeThemeService = nativeThemeService;
			_accentColorService = accentColorService;
		}

		// Private Helpers
		/// <summary>
		/// Notifies that all theme-related properties have changed.
		/// Required because changing one RadioButton affects the others.
		/// </summary>
		private void NotifyThemePropertiesChanged()
		{
			OnPropertyChanged(nameof(IsSystemTheme));
			OnPropertyChanged(nameof(IsLightTheme));
			OnPropertyChanged(nameof(IsDarkTheme));
		}
		/// <summary>
		/// Notifies that all backdrop-related properties have changed.
		/// Required because changing one RadioButton affects the others.
		/// </summary>
		private void NotifyBackdropPropertiesChanged()
		{
			OnPropertyChanged(nameof(IsMicaBackdrop));
			OnPropertyChanged(nameof(IsMicaAltBackdrop));
			OnPropertyChanged(nameof(IsAcrylicBackdrop));
			OnPropertyChanged(nameof(IsNoneBackdrop));
		}

		//
		/// <summary>
		/// Notifies that all accent color-related properties have changed.
		/// </summary>
		private void NotifyAccentPropertiesChanged()
		{
			OnPropertyChanged(nameof(UseSystemAccentColor));
			OnPropertyChanged(nameof(CustomAccentColor));
			OnPropertyChanged(nameof(CustomAccentColorVisibility));
		}
	}
}