using AppBase.Core.Helpers;
using AppBase.Services.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;

namespace AppBase.Core.Services.Theme.Native
{
	/// <summary>
	/// Provides custom accent color management for WinUI 3 controls.
	/// Injects a ResourceDictionary with accent brush overrides into
	/// Application.Current.Resources to shadow XamlControlsResources ThemeDictionaries.
	/// Keys sourced from ThemeResourceKeys, values from ThemeTokens.
	/// </summary>
	public class NativeAccentColorService : INativeAccentColorService
	{
		// Fields
		private readonly ILogger<NativeAccentColorService> _logger;
		private readonly ISettingsService _settingsService;
		private readonly INativeThemeService _nativeThemeService;
		private FrameworkElement? _rootElement;
		private ResourceDictionary? _overrideDictionary;

		// Public Properties
		/// <summary>
		/// Gets whether the service has been initialized with a root element.
		/// </summary>
		public bool IsInitialized => _rootElement != null;
		/// <summary>
		/// Gets or sets whether to use the Windows system accent color.
		/// </summary>
		public bool UseSystemAccentColor
		{
			get => _settingsService.Settings.UseSystemAccentColor;
			set
			{
				if (_settingsService.Settings.UseSystemAccentColor == value)
				{
					return;
				}

				_settingsService.Settings.UseSystemAccentColor = value;
				_logger.LogInformation("UseSystemAccentColor changed to {Value}", value);

				ApplyAccentColor();
			}
		}
		/// <summary>
		/// Gets or sets the custom accent color used when UseSystemAccentColor is false.
		/// </summary>
		public Color CustomAccentColor
		{
			get => ColorHelper.ParseHex(_settingsService.Settings.CustomAccentColorHex, Color.FromArgb(255, 0, 120, 212));
			set
			{
				string hex = ColorHelper.ToHex(value);

				if (_settingsService.Settings.CustomAccentColorHex == hex)
				{
					return;
				}

				_settingsService.Settings.CustomAccentColorHex = hex;
				_logger.LogInformation("CustomAccentColor changed to {Hex}", hex);

				if (!UseSystemAccentColor)
				{
					ApplyAccentColor();
				}
			}
		}

		// Constructor
		public NativeAccentColorService(
			ILogger<NativeAccentColorService> logger,
			ISettingsService settingsService,
			INativeThemeService nativeThemeService)
		{
			_logger = logger;
			_settingsService = settingsService;
			_nativeThemeService = nativeThemeService;

			_logger.LogInformation("NativeAccentColorService constructed.");
		}

		// Public Methods
		public void Initialize(FrameworkElement rootElement)
		{
			if (rootElement == null)
			{
				_logger.LogError("Initialize called with null rootElement.");
				throw new ArgumentNullException(nameof(rootElement));
			}

			_rootElement = rootElement;

			if (!UseSystemAccentColor)
			{
				_nativeThemeService.ForceThemeRefresh();
			}

			_logger.LogInformation("NativeAccentColorService initialized.");
		}
		public void ApplyAccentColor()
		{
			if (_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme)
			{
				_logger.LogInformation("ApplyAccentColor skipped — TheoryTheme is active.");
				return;
			}

			if (UseSystemAccentColor)
			{
				RemoveAccentOverride();
			}
			else
			{
				InjectAccentOverride(CustomAccentColor);
			}

			if (IsInitialized)
			{
				_nativeThemeService.ForceThemeRefresh();
			}
		}

		// Private Helpers
		private void InjectAccentOverride(Color color)
		{
			RemoveAccentOverride();

			ResourceDictionary overrideDict = new ResourceDictionary();
			overrideDict.ThemeDictionaries["Light"] = BuildThemeDictionary(color);
			overrideDict.ThemeDictionaries["Dark"] = BuildThemeDictionary(color);

			Application.Current.Resources.MergedDictionaries.Add(overrideDict);
			_overrideDictionary = overrideDict;

			_logger.LogInformation("Accent override dictionary injected for color {Hex}", ColorHelper.ToHex(color));
		}
		private void RemoveAccentOverride()
		{
			if (_overrideDictionary == null)
			{
				return;
			}

			Application.Current.Resources.MergedDictionaries.Remove(_overrideDictionary);
			_overrideDictionary = null;

			_logger.LogInformation("Accent override dictionary removed. Reverting to system accent color.");
		}

		// Private Methods — Dictionary Construction
		/// <summary>
		/// Builds a ResourceDictionary that applies the chosen color directly to all
		/// accent fill and text brush keys. Keys sourced from ThemeResourceKeys,
		/// alpha values from ThemeTokens.NativeAccentColor.
		/// </summary>
		private static ResourceDictionary BuildThemeDictionary(Color color)
		{
			ResourceDictionary dict = new ResourceDictionary();
			Color textOnAccent = ColorHelper.GetTextOnColor(color);

			// SystemAccentColor keys
			dict[NativeThemeResourceKeys.SystemAccentColors.SystemAccentColor] = color;
			dict[NativeThemeResourceKeys.SystemAccentColors.Light1] = color;
			dict[NativeThemeResourceKeys.SystemAccentColors.Light2] = color;
			dict[NativeThemeResourceKeys.SystemAccentColors.Light3] = color;
			dict[NativeThemeResourceKeys.SystemAccentColors.Dark1] = color;
			dict[NativeThemeResourceKeys.SystemAccentColors.Dark2] = color;
			dict[NativeThemeResourceKeys.SystemAccentColors.Dark3] = color;

			// AccentFill brushes
			dict[NativeThemeResourceKeys.AccentFills.Default] = new SolidColorBrush(color);
			dict[NativeThemeResourceKeys.AccentFills.Secondary] = new SolidColorBrush(color);
			dict[NativeThemeResourceKeys.AccentFills.Tertiary] = new SolidColorBrush(ColorHelper.WithAlpha(color, SharedThemeTokens.NativeAccentColor.AlphaFillTertiary));
			dict[NativeThemeResourceKeys.AccentFills.SelectedTextBackground] = new SolidColorBrush(color);

			// TextOnAccent brushes
			dict[NativeThemeResourceKeys.TextOnAccent.Primary] = new SolidColorBrush(textOnAccent);
			dict[NativeThemeResourceKeys.TextOnAccent.Secondary] = new SolidColorBrush(ColorHelper.WithAlpha(textOnAccent, SharedThemeTokens.NativeAccentColor.AlphaTextOnAccentSecondary));
			dict[NativeThemeResourceKeys.TextOnAccent.SelectedText] = new SolidColorBrush(textOnAccent);

			// AccentText brushes
			dict[NativeThemeResourceKeys.AccentText.Primary] = new SolidColorBrush(color);
			dict[NativeThemeResourceKeys.AccentText.Secondary] = new SolidColorBrush(color);
			dict[NativeThemeResourceKeys.AccentText.Tertiary] = new SolidColorBrush(color);

			return dict;
		}
	}
}
