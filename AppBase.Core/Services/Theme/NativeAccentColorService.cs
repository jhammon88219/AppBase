using AppBase.Core.Helpers;
using AppBase.Services.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Provides custom accent color management for WinUI 3 controls.
	/// Injects a ResourceDictionary with accent brush overrides into
	/// Application.Current.Resources to shadow XamlControlsResources ThemeDictionaries.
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
			//get => ParseHex(_settingsService.Settings.CustomAccentColorHex);
			get => ColorHelper.ParseHex(_settingsService.Settings.CustomAccentColorHex, Color.FromArgb(255, 0, 120, 212));
			set
			{
				//string hex = ColorToHex(value);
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

			// If we pre-injected the dictionary at startup, trigger a refresh now that
			// the UI is loaded to ensure all controls pick up the override.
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
		private void InjectAccentOverride(Color color)
		{
			// Remove existing override before re-injecting
			RemoveAccentOverride();

			ResourceDictionary overrideDict = new ResourceDictionary();
			overrideDict.ThemeDictionaries["Light"] = BuildThemeDictionary(color);
			overrideDict.ThemeDictionaries["Dark"] = BuildThemeDictionary(color);

			// Add as last MergedDictionary — last-in-wins for resource lookup,
			// which lets us shadow XamlControlsResources' internal ThemeDictionaries.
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
		/// accent fill and text brush keys. The same dictionary is used for both
		/// Light and Dark theme entries while the injection mechanism is being validated.
		/// </summary>
		private static ResourceDictionary BuildThemeDictionary(Color color)
		{
			ResourceDictionary dict = new ResourceDictionary();
			Color textOnAccent = ColorHelper.GetTextOnColor(color);

			// SystemAccentColor keys — used by custom XAML via {ThemeResource SystemAccentColor}
			dict["SystemAccentColor"] = color;
			dict["SystemAccentColorLight1"] = color;
			dict["SystemAccentColorLight2"] = color;
			dict["SystemAccentColorLight3"] = color;
			dict["SystemAccentColorDark1"] = color;
			dict["SystemAccentColorDark2"] = color;
			dict["SystemAccentColorDark3"] = color;

			// AccentFill brushes — control backgrounds (AccentButton, ToggleButton checked, etc.)
			dict["AccentFillColorDefaultBrush"] = new SolidColorBrush(color);
			dict["AccentFillColorSecondaryBrush"] = new SolidColorBrush(color);
			dict["AccentFillColorTertiaryBrush"] = new SolidColorBrush(ColorHelper.WithAlpha(color, 204));

			dict["AccentFillColorSelectedTextBackgroundBrush"] = new SolidColorBrush(color);

			// TextOnAccent brushes — foreground for text on accent-colored backgrounds
			dict["TextOnAccentFillColorPrimaryBrush"] = new SolidColorBrush(textOnAccent);
			dict["TextOnAccentFillColorSecondaryBrush"] = new SolidColorBrush(ColorHelper.WithAlpha(textOnAccent, 178));

			dict["TextOnAccentFillColorSelectedTextBrush"] = new SolidColorBrush(textOnAccent);

			// AccentText brushes — accent-colored text on normal backgrounds
			dict["AccentTextFillColorPrimaryBrush"] = new SolidColorBrush(color);
			dict["AccentTextFillColorSecondaryBrush"] = new SolidColorBrush(color);
			dict["AccentTextFillColorTertiaryBrush"] = new SolidColorBrush(color);

			return dict;
		}
	}
}
