using AppBase.Core.Helpers;
using AppBase.Core.Services.Theme;
using AppBase.Core.Services.Theme.Native;
using AppBase.Core.Services.Theme.Theory;
using AppBase.Services.Navigation;
using AppBase.Services.Settings;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Windows.UI;

// THIS IS A SETTINGS PAGE (For Theme Settings).
// SETTINGS FROM A DIFFERENT CATEGORY WOULD GO IN A NEW/DIFFERENT SETTINGS PAGE.

namespace AppBase.Core.ViewModels
{
	public partial class ThemeSettingsViewModel : ObservableObject, INavigationAware, INavigationGuard
	{
		// Private Fields
		/// Services
		private readonly ISettingsService _settingsService;
		private readonly INativeThemeService _nativeThemeService;
		private readonly INativeBackdropService _nativeBackdropService;
		private readonly INativeAccentColorService _nativeAccentColorService;
		private readonly ITheoryThemeService _theoryThemeService;
		private readonly ILogger<ThemeSettingsViewModel> _logger;
		/// TheoryTheme
		private DispatcherTimer? _theoryThemeColorDebounceTimer;
		private Color _theoryThemePendingColor;
		private bool _priorIsDark = false;
		private TheoryThemePreset? _selectedTheoryThemePreset;
		private bool _isApplyingPreset;
		private static readonly IReadOnlyList<TheoryThemePreset> TheoryThemeAllPresets = new[]
		{
			new TheoryThemePreset("Parchment", "#E8E2D4"),
			new TheoryThemePreset("Slate",     "#C5CCE0"),
			new TheoryThemePreset("Sage",      "#C8D9C8"),
			new TheoryThemePreset("Ember",     "#E0C8BC"),
			new TheoryThemePreset("Dusk",      "#D4C8E0"),
			new TheoryThemePreset("Ink",       "#1E2230"),
			new TheoryThemePreset("Forest",    "#1A2E20"),
			new TheoryThemePreset("Rust",      "#2E1E14"),
			new TheoryThemePreset("Violet",    "#221A2E"),
			new TheoryThemePreset("Carbon",    "#1A1A1C"),
		};
		private static readonly IReadOnlyList<TheoryThemePreset> LightPresetsList = TheoryThemeAllPresets.Take(5).ToArray();
		private static readonly IReadOnlyList<TheoryThemePreset> DarkPresetsList = TheoryThemeAllPresets.Skip(5).ToArray();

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

		// Step 7 Added
		/// <summary>
		/// Gets or sets whether Backdrop theme mode is selected.
		/// </summary>
		public bool IsBackdropTheme
		{
			get => _nativeThemeService.ThemeMode == ThemeMode.Backdrop;
			set
			{
				if (value && _nativeThemeService.ThemeMode != ThemeMode.Backdrop)
				{
					_nativeThemeService.ThemeMode = ThemeMode.Backdrop;
					NotifyThemePropertiesChanged();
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


		// Step 7 Replace
		/// <summary>
		/// Controls visibility of the backdrop picker.
		/// Hidden when TheoryTheme is active — backdrop is forced off in that mode.
		/// </summary>
		public Visibility IsBackdropPickerVisibleOLD =>
			_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme
				? Visibility.Collapsed
				: Visibility.Visible;
		// With
		/// <summary>
		/// Controls visibility of the backdrop picker panel.
		/// Changed: only visible when Backdrop theme mode is active.
		/// </summary>
		public Visibility IsBackdropPickerVisible =>
			_nativeThemeService.ThemeMode == ThemeMode.Backdrop
				? Visibility.Visible
				: Visibility.Collapsed;


		#endregion

		#region Theory Theme Properties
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
					_priorIsDark = _nativeThemeService.ActualTheme == ElementTheme.Dark;

					_selectedTheoryThemePreset = _priorIsDark
						? TheoryThemeAllPresets.First(p => p.ColorHex == "#1E2230")
						: TheoryThemeAllPresets.First(p => p.ColorHex == "#E8E2D4");

					_settingsService.Settings.TheoryThemeBackgroundColorHex = _selectedTheoryThemePreset.ColorHex;

					_nativeThemeService.ThemeMode = ThemeMode.TheoryTheme;

					NotifyThemePropertiesChanged();
					NotifyTheoryThemePropertiesChanged();
				}
			}
		}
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
			get => ColorHelper.ParseHex(_settingsService.Settings.TheoryThemeBackgroundColorHex, Color.FromArgb(255, 26, 26, 46));
			set
			{
				string hex = ColorHelper.ToHex(value);
				if (_settingsService.Settings.TheoryThemeBackgroundColorHex == hex)
				{
					return;
				}

				_theoryThemePendingColor = value;

				if (_theoryThemeColorDebounceTimer == null)
				{
					_theoryThemeColorDebounceTimer = new DispatcherTimer
					{
						Interval = TimeSpan.FromMilliseconds(150)
					};
					_theoryThemeColorDebounceTimer.Tick += OnTheoryColorDebounceTimerTick;
				}

				_theoryThemeColorDebounceTimer.Stop();
				_theoryThemeColorDebounceTimer.Start();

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
		/// <summary>
		/// The full preset list — light presets first, then dark.
		/// </summary>
		/// <summary>
		/// Light preset swatches.
		/// </summary>
		public IReadOnlyList<TheoryThemePreset> LightPresets => LightPresetsList;
		/// <summary>
		/// Dark preset swatches.
		/// </summary>
		public IReadOnlyList<TheoryThemePreset> DarkPresets => DarkPresetsList;
		/// <summary>
		/// The currently selected preset swatch.
		/// Setting this applies the preset color immediately.
		/// </summary>
		/// <summary>
		/// The currently selected preset swatch.
		/// Setting this applies the preset color immediately.
		/// </summary>
		public TheoryThemePreset? SelectedPreset
		{
			get => _selectedTheoryThemePreset;
			set
			{
				if (_selectedTheoryThemePreset == value || value == null || _isApplyingPreset)
				{
					return;
				}

				_isApplyingPreset = true;
				try
				{
					_selectedTheoryThemePreset = value;
					OnPropertyChanged();

					_settingsService.Settings.TheoryThemeBackgroundColorHex = value.ColorHex;

					if (_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme)
					{
						_theoryThemeService.Apply();
						_nativeThemeService.ForceThemeRefresh();
					}

					OnPropertyChanged(nameof(TheoryThemeBackgroundColor));
					OnPropertyChanged(nameof(TheoryThemeBackgroundColorBrush));
					OnPropertyChanged(nameof(IsCustomBackgroundColor));
					OnPropertyChanged(nameof(CustomBackgroundColorBorderBrush));
				}
				finally
				{
					_isApplyingPreset = false;
				}
			}
		}
		/// <summary>
		/// True when TheoryTheme is active and no preset is selected (custom color mode).
		/// Drives the accent border on the custom color picker area.
		/// </summary>
		public bool IsCustomBackgroundColor => _nativeThemeService.ThemeMode == ThemeMode.TheoryTheme
			&& _selectedTheoryThemePreset == null;
		/// <summary>
		/// Accent border brush when custom color is active, transparent otherwise.
		/// Avoids needing a converter in XAML.
		/// </summary>
		public SolidColorBrush CustomBackgroundColorBorderBrush => IsCustomBackgroundColor
			? new SolidColorBrush((_theoryThemeService.CurrentPalette?.Accent
				?? Microsoft.UI.Colors.Transparent))
			: new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		/// <summary>
		/// Pre-computed brush for the TheoryTheme background color swatch button.
		/// Always reflects the active background color regardless of preset/custom mode.
		/// Avoids needing a converter in XAML.
		/// </summary>
		public SolidColorBrush TheoryThemeBackgroundColorBrush => new SolidColorBrush(TheoryThemeBackgroundColor);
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
		/// <summary>
		/// Controls visibility of the accent color section.
		/// Hidden when TheoryTheme is active — accent is derived automatically in that mode.
		/// </summary>
		public Visibility IsAccentColorPickerVisible =>
			_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme
				? Visibility.Collapsed
				: Visibility.Visible;
		/// <summary>
		/// Pre-computed brush for the accent color swatch button.
		/// Avoids needing a converter in XAML.
		/// </summary>
		public SolidColorBrush CustomAccentColorBrush => new SolidColorBrush(_nativeAccentColorService.CustomAccentColor);
		#endregion

		// CTOR
		public ThemeSettingsViewModel(ILogger<ThemeSettingsViewModel> logger,
								      ISettingsService settingsService,
								      INativeThemeService nativeThemeService,
								      INativeBackdropService nativeBackdropService,
								      INativeAccentColorService nativeAccentColorService,
								      ITheoryThemeService theoryThemeService)
		{
			_logger = logger;
			_settingsService = settingsService;
			_nativeThemeService = nativeThemeService;
			_nativeBackdropService = nativeBackdropService;
			_nativeAccentColorService = nativeAccentColorService;
			_theoryThemeService = theoryThemeService;

			// If TT is already active on launch, try to match saved color to a preset
			// Ask if this has to go here...
			if (_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme)
			{
				_selectedTheoryThemePreset = FindMatchingPreset(_settingsService.Settings.TheoryThemeBackgroundColorHex);
			}

			_logger.LogInformation("ThemeSettingsViewModel constructed.");
		}

		// Property Changed Notification

		// Step 8 Replace
		private void NotifyThemePropertiesChangedOLD()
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
		// With
		private void NotifyThemePropertiesChanged()
		{
			OnPropertyChanged(nameof(IsSystemTheme));
			OnPropertyChanged(nameof(IsLightTheme));
			OnPropertyChanged(nameof(IsDarkTheme));
			OnPropertyChanged(nameof(IsTheoryTheme));
			// Added: Backdrop mode radio button state
			OnPropertyChanged(nameof(IsBackdropTheme));
			OnPropertyChanged(nameof(IsBackdropPickerVisible));
			OnPropertyChanged(nameof(IsAccentColorPickerVisible));
			OnPropertyChanged(nameof(IsTheoryThemePanelVisible));

			_nativeAccentColorService.ApplyAccentColor();

			// Reapply backdrop when switching themes — applies or removes
			// system backdrop based on whether Backdrop mode is active.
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
			OnPropertyChanged(nameof(CustomAccentColorBrush));
		}
		private void NotifyTheoryThemePropertiesChanged()
		{
			OnPropertyChanged(nameof(IsComplementaryHarmony));
			OnPropertyChanged(nameof(IsSplitComplementaryHarmony));
			OnPropertyChanged(nameof(IsMonochromaticHarmony));
			OnPropertyChanged(nameof(IsTheoryThemePanelVisible));
			OnPropertyChanged(nameof(TheoryThemeBackgroundColor));
			OnPropertyChanged(nameof(TheoryThemeBackgroundColorBrush));
			OnPropertyChanged(nameof(SelectedPreset));
			OnPropertyChanged(nameof(IsCustomBackgroundColor));
			OnPropertyChanged(nameof(CustomBackgroundColorBorderBrush));
		}

		// Theory Theme Helpers
		private TheoryThemePreset? FindMatchingPreset(string colorHex)
		{
			foreach (TheoryThemePreset preset in TheoryThemeAllPresets)
			{
				if (preset.ColorHex.Equals(colorHex, StringComparison.OrdinalIgnoreCase))
				{
					return preset;
				}
			}

			return null;
		}


		// Event Handlers
		private void OnTheoryColorDebounceTimerTick(object? sender, object e)
		{
			_theoryThemeColorDebounceTimer!.Stop();

			string hex = ColorHelper.ToHex(_theoryThemePendingColor);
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
			// Added: keep swatch brush in sync with custom color
			OnPropertyChanged(nameof(TheoryThemeBackgroundColorBrush));

			_selectedTheoryThemePreset = null;
			OnPropertyChanged(nameof(SelectedPreset));
			OnPropertyChanged(nameof(IsCustomBackgroundColor));
			OnPropertyChanged(nameof(CustomBackgroundColorBorderBrush));
		}

		// Navigation
		/// INavigationAware
		public Task OnNavigatedToAsync(NavigationContext context)
		{
			_logger.LogDebug("Navigated to Settings.");
			return Task.CompletedTask;
		}
		/// INavigationGuard
		public NavigationBlocker? GetNavigationBlocker()
		{
			return null;
		}
	}
}