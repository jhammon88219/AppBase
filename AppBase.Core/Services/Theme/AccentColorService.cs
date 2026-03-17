using AppBase.Services.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;

// FOR TESTING. MOVE TO NativeThemeService once working.

namespace AppBase.Core.Services.Theme
{
	public interface IAccentColorService
	{
		/// <summary>
		/// Initializes the service with the root element needed for ForceThemeRefresh.
		/// Must be called after the window content is loaded.
		/// </summary>
		/// <param name="rootElement">The root FrameworkElement (typically the root Grid).</param>
		void Initialize(FrameworkElement rootElement);
		/// <summary>
		/// Gets whether the service has been initialized with a root element.
		/// </summary>
		bool IsInitialized { get; }
		/// <summary>
		/// Gets or sets whether to use the Windows system accent color.
		/// When true, no custom overrides are applied and controls follow system settings.
		/// When false, the CustomAccentColor is applied to all WinUI 3 controls.
		/// </summary>
		bool UseSystemAccentColor { get; set; }
		/// <summary>
		/// Gets or sets the custom accent color.
		/// Only applied when UseSystemAccentColor is false.
		/// Changes are persisted to settings and applied immediately.
		/// </summary>
		Color CustomAccentColor { get; set; }
		/// <summary>
		/// Applies or removes the accent color override based on current settings.
		/// Call once at startup (before UI loads) to pre-inject the ResourceDictionary.
		/// Runtime changes to UseSystemAccentColor and CustomAccentColor call this automatically.
		/// </summary>
		void ApplyAccentColor();
	}

	public class AccentColorService : IAccentColorService
	{
		// Fields
		private readonly ILogger<AccentColorService> _logger;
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
			get => ParseHex(_settingsService.Settings.CustomAccentColorHex);
			set
			{
				string hex = ColorToHex(value);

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
		public AccentColorService(
			ILogger<AccentColorService> logger,
			ISettingsService settingsService,
			INativeThemeService nativeThemeService)
		{
			_logger = logger;
			_settingsService = settingsService;
			_nativeThemeService = nativeThemeService;

			_logger.LogInformation("AccentColorService constructed.");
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

			// If we pre-injected the dictionary at startup, trigger a refresh now
			// that the UI is loaded to ensure all controls pick up the override.
			if (!UseSystemAccentColor)
			{
				_nativeThemeService.ForceThemeRefresh();
			}

			_logger.LogInformation("AccentColorService initialized.");
		}
		public void ApplyAccentColor()
		{
			if (UseSystemAccentColor)
			{
				RemoveAccentOverride();
			}
			else
			{
				InjectAccentOverride(CustomAccentColor);
			}

			// Only ForceThemeRefresh if the UI is loaded; otherwise, controls will
			// pick up the correct resources on their first render.
			if (IsInitialized)
			{
				_nativeThemeService.ForceThemeRefresh();
			}
		}

		// Private Methods — Dictionary Management
		private void InjectAccentOverride(Color color)
		{
			// Remove existing override before re-injecting
			RemoveAccentOverride();

			ResourceDictionary themeDict = BuildThemeDictionary(color);

			ResourceDictionary overrideDict = new ResourceDictionary();
			overrideDict.ThemeDictionaries["Light"] = BuildThemeDictionary(color);
			overrideDict.ThemeDictionaries["Dark"] = BuildThemeDictionary(color);

			// Add as last MergedDictionary — last-in-wins for resource lookup,
			// which is what lets us shadow XamlControlsResources' internal ThemeDictionaries.
			Application.Current.Resources.MergedDictionaries.Add(overrideDict);
			_overrideDictionary = overrideDict;

			_logger.LogInformation("Accent override dictionary injected for color {Hex}", ColorToHex(color));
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
		/// accent fill and text brush keys. No shade shifting — the color the user picked
		/// is exactly what appears on controls. The same dictionary is used for both
		/// Light and Dark theme entries for now, keeping behavior simple and predictable
		/// while the injection mechanism is being validated.
		/// </summary>
		private static ResourceDictionary BuildThemeDictionary(Color color)
		{
			ResourceDictionary dict = new ResourceDictionary();
			Color textOnAccent = GetTextOnAccentColor(color);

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
			dict["AccentFillColorTertiaryBrush"] = new SolidColorBrush(WithAlpha(color, 204));  // 80% opacity
			dict["AccentFillColorSelectedTextBackgroundBrush"] = new SolidColorBrush(color);

			// TextOnAccent brushes — foreground for text sitting on accent-colored backgrounds
			dict["TextOnAccentFillColorPrimaryBrush"] = new SolidColorBrush(textOnAccent);
			dict["TextOnAccentFillColorSecondaryBrush"] = new SolidColorBrush(WithAlpha(textOnAccent, 178));  // 70% opacity
			dict["TextOnAccentFillColorSelectedTextBrush"] = new SolidColorBrush(textOnAccent);

			// AccentText brushes — accent-colored text on normal (non-accent) backgrounds
			dict["AccentTextFillColorPrimaryBrush"] = new SolidColorBrush(color);
			dict["AccentTextFillColorSecondaryBrush"] = new SolidColorBrush(color);
			dict["AccentTextFillColorTertiaryBrush"] = new SolidColorBrush(color);

			return dict;
		}

		// Private Methods — Color Helpers
		/// <summary>
		/// Determines whether white or near-black text should be used on the given accent
		/// background based on WCAG relative luminance.
		/// </summary>
		private static Color GetTextOnAccentColor(Color accentColor)
		{
			double r = accentColor.R / 255.0;
			double g = accentColor.G / 255.0;
			double b = accentColor.B / 255.0;

			r = r <= 0.03928 ? r / 12.92 : Math.Pow((r + 0.055) / 1.055, 2.4);
			g = g <= 0.03928 ? g / 12.92 : Math.Pow((g + 0.055) / 1.055, 2.4);
			b = b <= 0.03928 ? b / 12.92 : Math.Pow((b + 0.055) / 1.055, 2.4);

			double luminance = (0.2126 * r) + (0.7152 * g) + (0.0722 * b);

			return luminance > 0.4
				? Color.FromArgb(255, 26, 26, 26)     // Near-black on light accent
				: Color.FromArgb(255, 255, 255, 255);  // White on dark/saturated accent
		}
		/// <summary>
		/// Returns a copy of the color with a different alpha byte.
		/// </summary>
		private static Color WithAlpha(Color color, byte alpha)
		{
			return Color.FromArgb(alpha, color.R, color.G, color.B);
		}
		/// <summary>
		/// Parses a "#RRGGBB" hex string into a Color with full opacity.
		/// Falls back to Windows blue if the string is malformed.
		/// </summary>
		private static Color ParseHex(string hex)
		{
			hex = hex.TrimStart('#');

			if (hex.Length != 6)
			{
				return Color.FromArgb(255, 0, 120, 212);  // Windows blue fallback
			}

			return Color.FromArgb(
				255,
				Convert.ToByte(hex.Substring(0, 2), 16),
				Convert.ToByte(hex.Substring(2, 2), 16),
				Convert.ToByte(hex.Substring(4, 2), 16)
			);
		}
		/// <summary>
		/// Converts a Color to a "#RRGGBB" hex string.
		/// </summary>
		private static string ColorToHex(Color color)
		{
			return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
		}
	}

	//-------------------------------------------------------------------------------------------------------------------------------------

	/// <summary>
	/// Represents a 7-shade accent color ramp derived from a single base color.
	/// Used to populate the Light and Dark theme accent brush overrides.
	/// </summary>
	public readonly struct AccentColorRamp
	{
		/// <summary>Lightest shade — Light3, used for accent text on dark backgrounds.</summary>
		public Color Light3 { get; }
		/// <summary>Light shade — Light2, used as accent fill on dark backgrounds (Dark theme default fill).</summary>
		public Color Light2 { get; }
		/// <summary>Slightly lighter shade — Light1.</summary>
		public Color Light1 { get; }
		/// <summary>The original base accent color.</summary>
		public Color Base { get; }
		/// <summary>Slightly darker shade — Dark1, used as accent fill hover state on light backgrounds.</summary>
		public Color Dark1 { get; }
		/// <summary>Darker shade — Dark2, used for accent text on light backgrounds.</summary>
		public Color Dark2 { get; }
		/// <summary>Darkest shade — Dark3.</summary>
		public Color Dark3 { get; }

		private AccentColorRamp(Color baseColor, Color light1, Color light2, Color light3, Color dark1, Color dark2, Color dark3)
		{
			Base = baseColor;
			Light1 = light1;
			Light2 = light2;
			Light3 = light3;
			Dark1 = dark1;
			Dark2 = dark2;
			Dark3 = dark3;
		}

		/// <summary>
		/// Generates a 7-shade ramp from a single base color using HSL lightness steps.
		/// Each step shifts lightness by 14 percentage points.
		/// </summary>
		/// <param name="baseColor">The base accent color to derive shades from.</param>
		/// <returns>A populated <see cref="AccentColorRamp"/>.</returns>
		public static AccentColorRamp Generate(Color baseColor)
		{
			ColorToHsl(baseColor, out double h, out double s, out double l);

			return new AccentColorRamp(
				baseColor,
				HslToColor(h, s, Clamp(l + 0.14, 0.0, 1.0)),  // Light1
				HslToColor(h, s, Clamp(l + 0.28, 0.0, 1.0)),  // Light2
				HslToColor(h, s, Clamp(l + 0.42, 0.0, 1.0)),  // Light3
				HslToColor(h, s, Clamp(l - 0.14, 0.0, 1.0)),  // Dark1
				HslToColor(h, s, Clamp(l - 0.28, 0.0, 1.0)),  // Dark2
				HslToColor(h, s, Clamp(l - 0.42, 0.0, 1.0))   // Dark3
			);
		}

		// -------------------------------------------------------------------------
		// Private HSL Helpers
		// -------------------------------------------------------------------------

		/// <summary>
		/// Converts an RGB Color to HSL components.
		/// H is in [0, 360], S and L are in [0.0, 1.0].
		/// </summary>
		private static void ColorToHsl(Color color, out double h, out double s, out double l)
		{
			double r = color.R / 255.0;
			double g = color.G / 255.0;
			double b = color.B / 255.0;

			double max = Math.Max(r, Math.Max(g, b));
			double min = Math.Min(r, Math.Min(g, b));
			double delta = max - min;

			l = (max + min) / 2.0;

			if (delta == 0.0)
			{
				h = 0.0;
				s = 0.0;
				return;
			}

			s = delta / (1.0 - Math.Abs(2.0 * l - 1.0));

			if (max == r)
			{
				h = ((g - b) / delta) % 6.0;
			}
			else if (max == g)
			{
				h = (b - r) / delta + 2.0;
			}
			else
			{
				h = (r - g) / delta + 4.0;
			}

			h *= 60.0;
			if (h < 0.0)
			{
				h += 360.0;
			}
		}

		/// <summary>
		/// Converts HSL components back to a Color.
		/// H is in [0, 360], S and L are in [0.0, 1.0].
		/// </summary>
		private static Color HslToColor(double h, double s, double l, byte alpha = 255)
		{
			double c = (1.0 - Math.Abs(2.0 * l - 1.0)) * s;
			double x = c * (1.0 - Math.Abs((h / 60.0) % 2.0 - 1.0));
			double m = l - c / 2.0;

			double r1, g1, b1;

			if (h < 60.0) { r1 = c; g1 = x; b1 = 0; }
			else if (h < 120.0) { r1 = x; g1 = c; b1 = 0; }
			else if (h < 180.0) { r1 = 0; g1 = c; b1 = x; }
			else if (h < 240.0) { r1 = 0; g1 = x; b1 = c; }
			else if (h < 300.0) { r1 = x; g1 = 0; b1 = c; }
			else { r1 = c; g1 = 0; b1 = x; }

			return Color.FromArgb(
				alpha,
				(byte)Math.Round(Clamp((r1 + m) * 255.0, 0.0, 255.0)),
				(byte)Math.Round(Clamp((g1 + m) * 255.0, 0.0, 255.0)),
				(byte)Math.Round(Clamp((b1 + m) * 255.0, 0.0, 255.0))
			);
		}

		private static double Clamp(double value, double min, double max)
		{
			return Math.Max(min, Math.Min(max, value));
		}
	}
}
