using AppBase.Core.Services.Theme;
using AppBase.Services.Settings;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml;
using System;
using Windows.UI;

namespace AppBase.ViewModels
{
	public partial class SettingsViewModel : ObservableObject
	{
		// Fields
		private readonly ISettingsService _settingsService;
		private readonly INativeThemeService _nativeThemeService;
		private readonly INativeBackdropService _nativeBackdropService;
		private readonly INativeAccentColorService _nativeAccentColorService;
		private readonly ITheoryThemeService _theoryThemeService;

		private DispatcherTimer? _theoryColorDebounceTimer;
		private Color _pendingTheoryColor;

		// Properties
		#region Theme Properties
		/// <summary>
		/// Gets or sets the current theme mode.
		/// Changes are applied immediately via NativeThemeService.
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
		/// <summary>
		/// Gets or sets whether TheoryTheme mode is selected.
		/// </summary>
		public bool IsTheoryTheme
		{
			get => _nativeThemeService.ThemeMode == ThemeMode.TheoryTheme;
			set
			{
				if (value && _nativeThemeService.ThemeMode != ThemeMode.TheoryTheme)
				{
					_nativeThemeService.ThemeMode = ThemeMode.TheoryTheme;
					NotifyThemePropertiesChanged();
					NotifyTheoryThemePropertiesChanged();
				}
			}
		}
		#endregion

		#region Backdrop Properties
		/// <summary>
		/// Gets or sets the current backdrop mode.
		/// Changes are applied immediately via NativeBackdropService.
		/// </summary>
		public BackdropMode BackdropMode
		{
			get => _nativeBackdropService.BackdropMode;
			set
			{
				if (_nativeBackdropService.BackdropMode != value)
				{
					_nativeBackdropService.BackdropMode = value;
					OnPropertyChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets whether Mica backdrop is selected.
		/// </summary>
		public bool IsMicaBackdrop
		{
			get => _nativeBackdropService.BackdropMode == BackdropMode.Mica;
			set
			{
				if (value && _nativeBackdropService.BackdropMode != BackdropMode.Mica)
				{
					_nativeBackdropService.BackdropMode = BackdropMode.Mica;
					NotifyBackdropPropertiesChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets whether Mica Alt backdrop is selected.
		/// </summary>
		public bool IsMicaAltBackdrop
		{
			get => _nativeBackdropService.BackdropMode == BackdropMode.MicaAlt;
			set
			{
				if (value && _nativeBackdropService.BackdropMode != BackdropMode.MicaAlt)
				{
					_nativeBackdropService.BackdropMode = BackdropMode.MicaAlt;
					NotifyBackdropPropertiesChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets whether Acrylic backdrop is selected.
		/// </summary>
		public bool IsAcrylicBackdrop
		{
			get => _nativeBackdropService.BackdropMode == BackdropMode.Acrylic;
			set
			{
				if (value && _nativeBackdropService.BackdropMode != BackdropMode.Acrylic)
				{
					_nativeBackdropService.BackdropMode = BackdropMode.Acrylic;
					NotifyBackdropPropertiesChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets whether no backdrop (solid color) is selected.
		/// </summary>
		public bool IsNoneBackdrop
		{
			get => _nativeBackdropService.BackdropMode == BackdropMode.None;
			set
			{
				if (value && _nativeBackdropService.BackdropMode != BackdropMode.None)
				{
					_nativeBackdropService.BackdropMode = BackdropMode.None;
					NotifyBackdropPropertiesChanged();
				}
			}
		}
		/// <summary>
		/// Controls visibility of the backdrop picker.
		/// Hidden when TheoryTheme is active — backdrop is forced off in that mode.
		/// </summary>
		public Visibility IsBackdropPickerVisible =>
			_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme
				? Visibility.Collapsed
				: Visibility.Visible;
		/// <summary>
		/// Controls visibility of the accent color section.
		/// Hidden when TheoryTheme is active — accent is derived automatically in that mode.
		/// </summary>
		public Visibility IsAccentColorPickerVisible =>
			_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme
				? Visibility.Collapsed
				: Visibility.Visible;
		/// <summary>
		/// Controls visibility of the TheoryTheme configuration panel.
		/// </summary>
		public Visibility IsTheoryThemePanelVisible =>
			_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme
				? Visibility.Visible
				: Visibility.Collapsed;
		/// <summary>
		/// Gets or sets the TheoryTheme background color.
		/// </summary>
		public Color TheoryThemeBackgroundColor
		{
			get => ParseHex(_settingsService.Settings.TheoryThemeBackgroundColorHex);
			set
			{
				string hex = ColorToHex(value);
				if (_settingsService.Settings.TheoryThemeBackgroundColorHex == hex)
				{
					return;
				}

				_pendingTheoryColor = value;

				if (_theoryColorDebounceTimer == null)
				{
					_theoryColorDebounceTimer = new DispatcherTimer
					{
						Interval = TimeSpan.FromMilliseconds(150)
					};
					_theoryColorDebounceTimer.Tick += OnTheoryColorDebounceTimerTick;
				}

				_theoryColorDebounceTimer.Stop();
				_theoryColorDebounceTimer.Start();

				OnPropertyChanged();
			}
		}
		/// <summary>
		/// Gets or sets whether Complementary harmony is selected.
		/// </summary>
		public bool IsComplementaryHarmony
		{
			get => _settingsService.Settings.TheoryThemeHarmonyMode == HarmonyMode.Complementary;
			set
			{
				if (value && _settingsService.Settings.TheoryThemeHarmonyMode != HarmonyMode.Complementary)
				{
					_settingsService.Settings.TheoryThemeHarmonyMode = HarmonyMode.Complementary;

					if (_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme)
					{
						_theoryThemeService.Apply();
						_nativeThemeService.ForceThemeRefresh();
					}
					else
					{
						_nativeThemeService.ThemeMode = ThemeMode.TheoryTheme;
					}

					NotifyTheoryThemePropertiesChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets whether SplitComplementary harmony is selected.
		/// </summary>
		public bool IsSplitComplementaryHarmony
		{
			get => _settingsService.Settings.TheoryThemeHarmonyMode == HarmonyMode.SplitComplementary;
			set
			{
				if (value && _settingsService.Settings.TheoryThemeHarmonyMode != HarmonyMode.SplitComplementary)
				{
					_settingsService.Settings.TheoryThemeHarmonyMode = HarmonyMode.SplitComplementary;

					if (_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme)
					{
						_theoryThemeService.Apply();
						_nativeThemeService.ForceThemeRefresh();
					}
					else
					{
						_nativeThemeService.ThemeMode = ThemeMode.TheoryTheme;
					}

					NotifyTheoryThemePropertiesChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets whether Monochromatic harmony is selected.
		/// </summary>
		public bool IsMonochromaticHarmony
		{
			get => _settingsService.Settings.TheoryThemeHarmonyMode == HarmonyMode.Monochromatic;
			set
			{
				if (value && _settingsService.Settings.TheoryThemeHarmonyMode != HarmonyMode.Monochromatic)
				{
					_settingsService.Settings.TheoryThemeHarmonyMode = HarmonyMode.Monochromatic;

					if (_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme)
					{
						_theoryThemeService.Apply();
						_nativeThemeService.ForceThemeRefresh();
					}
					else
					{
						_nativeThemeService.ThemeMode = ThemeMode.TheoryTheme;
					}

					NotifyTheoryThemePropertiesChanged();
				}
			}
		}
		#endregion

		#region Accent Color Properties
		/// <summary>
		/// Gets or sets whether to use the Windows system accent color.
		/// </summary>
		public bool UseSystemAccentColor
		{
			get => _nativeAccentColorService.UseSystemAccentColor;
			set
			{
				if (_nativeAccentColorService.UseSystemAccentColor != value)
				{
					_nativeAccentColorService.UseSystemAccentColor = value;
					NotifyAccentPropertiesChanged();
				}
			}
		}
		/// <summary>
		/// Gets or sets the custom accent color used when UseSystemAccentColor is false.
		/// </summary>
		public Color CustomAccentColor
		{
			get => _nativeAccentColorService.CustomAccentColor;
			set
			{
				if (!_nativeAccentColorService.CustomAccentColor.Equals(value))
				{
					_nativeAccentColorService.CustomAccentColor = value;
					OnPropertyChanged();
				}
			}
		}
		/// <summary>
		/// Controls visibility of the custom color picker section.
		/// </summary>
		public Visibility CustomAccentColorVisibility =>
			UseSystemAccentColor ? Visibility.Collapsed : Visibility.Visible;
		#endregion

		// Platform Capability Properties (read-only) FLAGGED FOR REMOVAL
		/// <summary>
		/// Gets whether Mica backdrop is supported on this system.
		/// </summary>
		public bool IsMicaSupported => _nativeBackdropService.IsMicaSupported;
		/// <summary>
		/// Gets whether Acrylic backdrop is supported on this system.
		/// </summary>
		public bool IsAcrylicSupported => _nativeBackdropService.IsAcrylicSupported;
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
		public SettingsViewModel(
			ISettingsService settingsService,
			INativeThemeService nativeThemeService,
			INativeBackdropService nativeBackdropService,
			INativeAccentColorService nativeAccentColorService,
			ITheoryThemeService theoryThemeService)
		{
			_settingsService = settingsService;
			_nativeThemeService = nativeThemeService;
			_nativeBackdropService = nativeBackdropService;
			_nativeAccentColorService = nativeAccentColorService;
			_theoryThemeService = theoryThemeService;
		}

		// Property Changed Notification
		private void NotifyThemePropertiesChanged()
		{
			OnPropertyChanged(nameof(IsSystemTheme));
			OnPropertyChanged(nameof(IsLightTheme));
			OnPropertyChanged(nameof(IsDarkTheme));
			OnPropertyChanged(nameof(IsTheoryTheme));
			OnPropertyChanged(nameof(IsBackdropPickerVisible));
			OnPropertyChanged(nameof(IsAccentColorPickerVisible));
			OnPropertyChanged(nameof(IsTheoryThemePanelVisible));

			_nativeAccentColorService.ApplyAccentColor();

			// Reapply backdrop when switching themes — restores correct root
			// background after TheoryTheme is removed. No-op if TheoryTheme is active.
			_nativeBackdropService.Reapply();
		}
		private void NotifyBackdropPropertiesChanged()
		{
			OnPropertyChanged(nameof(IsMicaBackdrop));
			OnPropertyChanged(nameof(IsMicaAltBackdrop));
			OnPropertyChanged(nameof(IsAcrylicBackdrop));
			OnPropertyChanged(nameof(IsNoneBackdrop));
		}
		private void NotifyAccentPropertiesChanged()
		{
			OnPropertyChanged(nameof(UseSystemAccentColor));
			OnPropertyChanged(nameof(CustomAccentColor));
			OnPropertyChanged(nameof(CustomAccentColorVisibility));
		}
		private void NotifyTheoryThemePropertiesChanged()
		{
			OnPropertyChanged(nameof(IsComplementaryHarmony));
			OnPropertyChanged(nameof(IsSplitComplementaryHarmony));
			OnPropertyChanged(nameof(IsMonochromaticHarmony));
			OnPropertyChanged(nameof(IsTheoryThemePanelVisible));
			OnPropertyChanged(nameof(TheoryThemeBackgroundColor));
		}

		private static Color ParseHex(string hex)
		{
			hex = hex.TrimStart('#');
			if (hex.Length != 6)
			{
				return Color.FromArgb(255, 26, 26, 46);
			}
			return Color.FromArgb(
				255,
				Convert.ToByte(hex.Substring(0, 2), 16),
				Convert.ToByte(hex.Substring(2, 2), 16),
				Convert.ToByte(hex.Substring(4, 2), 16));
		}
		private static string ColorToHex(Color color)
		{
			return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
		}

		// Event Handlerss
		private void OnTheoryColorDebounceTimerTick(object? sender, object e)
		{
			_theoryColorDebounceTimer!.Stop();

			string hex = ColorToHex(_pendingTheoryColor);
			_settingsService.Settings.TheoryThemeBackgroundColorHex = hex;

			if (_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme)
			{
				_theoryThemeService.Apply();
				_nativeThemeService.ForceThemeRefresh();
			}
			else
			{
				_nativeThemeService.ThemeMode = ThemeMode.TheoryTheme;
			}

			OnPropertyChanged(nameof(TheoryThemeBackgroundColor));
		}
	}
}

// Is the debounce timer here good SOC?
// ParseHex and ColorToHex, do they truely belong here?
// I dont think I want the platform capability properties to be shown. Does the code use it elsewhere, is it needed?
// Private Helpers as a section comment too vauge. The Notify' ones and ones with 'On at the beginning are part of what patterns? Need better section names.