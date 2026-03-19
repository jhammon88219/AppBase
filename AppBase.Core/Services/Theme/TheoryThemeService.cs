using AppBase.Services.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Derives a full color palette from a user-chosen background color using color theory,
	/// then injects it into WinUI 3 resources as brush overrides.
	/// </summary>
	public class TheoryThemeService : ITheoryThemeService
	{
		// Fields
		private readonly ILogger<TheoryThemeService> _logger;
		private readonly ISettingsService _settingsService;
		private FrameworkElement? _rootElement;
		private ResourceDictionary? _overrideDictionary;

		// Public Properties
		public bool IsInitialized => _rootElement != null;
		public TheoryColorPalette? CurrentPalette { get; private set; }

		// Constructor
		public TheoryThemeService(
			ILogger<TheoryThemeService> logger,
			ISettingsService settingsService)
		{
			_logger = logger;
			_settingsService = settingsService;

			_logger.LogInformation("TheoryThemeService constructed.");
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
			_logger.LogInformation("TheoryThemeService initialized.");
		}
		public void Apply()
		{
			Color background = ParseHex(_settingsService.Settings.TheoryThemeBackgroundColorHex);
			HarmonyMode harmonyMode = _settingsService.Settings.TheoryThemeHarmonyMode;

			TheoryColorPalette palette = BuildPalette(background, harmonyMode);
			CurrentPalette = palette;

			RemoveOverride();

			ResourceDictionary overrideDict = new ResourceDictionary();
			overrideDict.ThemeDictionaries["Light"] = BuildThemeDictionary(palette);
			overrideDict.ThemeDictionaries["Dark"] = BuildThemeDictionary(palette);

			//Application.Current.Resources.MergedDictionaries.Add(overrideDict);

			//_logger.LogInformation("MergedDictionaries count after inject: {Count}", Application.Current.Resources.MergedDictionaries.Count);

			//_overrideDictionary = overrideDict;
			Application.Current.Resources.MergedDictionaries.Add(overrideDict);
			_overrideDictionary = overrideDict;

			ApplyRootBackground(palette.Background);
			 
			_logger.LogInformation(
				"TheoryTheme applied. Background: {Background}, Harmony: {Harmony}, IsDark: {IsDark}",
				_settingsService.Settings.TheoryThemeBackgroundColorHex,
				harmonyMode,
				palette.IsDark);
		}
		public void Remove()
		{
			RemoveOverride();
			ClearRootBackground();
			CurrentPalette = null;

			_logger.LogInformation("TheoryTheme removed.");
		}

		// Private Methods — Palette Building
		private static TheoryColorPalette BuildPalette(Color background, HarmonyMode harmonyMode)
		{
			(double h, double s, double l) = RgbToHsl(background.R, background.G, background.B);
			double luminance = GetLuminance(background.R, background.G, background.B);
			bool isDark = luminance < 0.40;

			double lift = CalculateSurfaceLift(l, isDark);

			Color surface = isDark
				? HslToColor(h, s, Math.Min(1.0, l + lift))
				: HslToColor(h, s, Math.Max(0.0, l - lift));

			Color surfaceAlt = isDark
				? HslToColor(h, s, Math.Min(1.0, l + (lift * 1.7)))
				: HslToColor(h, s, Math.Max(0.0, l - (lift * 1.7)));

			Color accent = DeriveAccent(h, s, l, harmonyMode);
			Color accentLight = DeriveAccentLight(accent, isDark);

			Color textPrimary = isDark
				? Color.FromArgb(255, 240, 239, 235)
				: Color.FromArgb(255, 20, 20, 20);

			Color textSecondary = isDark
				? Color.FromArgb(160, 240, 239, 235)
				: Color.FromArgb(153, 20, 20, 20);

			Color textOnAccent = GetTextOnAccentColor(accent);

			Color stroke = isDark
				? Color.FromArgb(31, 255, 255, 255)
				: Color.FromArgb(26, 0, 0, 0);

			return new TheoryColorPalette(
				background,
				surface,
				surfaceAlt,
				accent,
				accentLight,
				textPrimary,
				textSecondary,
				textOnAccent,
				stroke,
				isDark,
				harmonyMode);
		}
		private static double CalculateSurfaceLift(double lightness, bool isDark)
		{
			if (isDark)
			{
				if (lightness < 0.10) return 0.12;
				if (lightness < 0.20) return 0.09;
				if (lightness < 0.35) return 0.07;
				return 0.05;
			}

			return 0.04;
		}
		private static Color DeriveAccent(double h, double s, double l, HarmonyMode harmonyMode)
		{
			double accentHue;
			double accentSaturation;
			double accentLightness = 0.55;

			switch (harmonyMode)
			{
				case HarmonyMode.Complementary:
					accentHue = (h + 180.0) % 360.0;
					accentSaturation = Math.Max(0.55, Math.Min(0.85, s < 0.20 ? 0.75 : s));
					break;

				case HarmonyMode.SplitComplementary:
					accentHue = (h + 150.0) % 360.0;
					accentSaturation = Math.Max(0.55, Math.Min(0.80, s < 0.20 ? 0.70 : s));
					break;

				case HarmonyMode.Monochromatic:
					accentHue = h;
					accentSaturation = Math.Min(1.0, s + 0.15);
					accentLightness = l > 0.50 ? 0.35 : 0.72;
					break;

				default:
					accentHue = (h + 180.0) % 360.0;
					accentSaturation = Math.Max(0.55, Math.Min(0.85, s < 0.20 ? 0.75 : s));
					break;
			}

			return HslToColor(accentHue, accentSaturation, accentLightness);
		}
		private static Color DeriveAccentLight(Color accent, bool isDark)
		{
			(double h, double s, double l) = RgbToHsl(accent.R, accent.G, accent.B);

			double newL = isDark
				? Math.Min(1.0, l + 0.15)
				: Math.Max(0.0, l - 0.12);

			return HslToColor(h, s, newL);
		}

		// Private Methods — Resource Injection
		private static ResourceDictionary BuildThemeDictionary(TheoryColorPalette palette)
		{
			ResourceDictionary dict = new ResourceDictionary();

			// Background and surface fills
			dict["ApplicationPageBackgroundThemeBrush"] = new SolidColorBrush(palette.Background);
			dict["SolidBackgroundFillColorBaseBrush"] = new SolidColorBrush(palette.Background);
			dict["SolidBackgroundFillColorSecondaryBrush"] = new SolidColorBrush(palette.Surface);
			dict["SolidBackgroundFillColorTertiaryBrush"] = new SolidColorBrush(palette.SurfaceAlt);
			dict["SolidBackgroundFillColorQuarternaryBrush"] = new SolidColorBrush(palette.SurfaceAlt);
			dict["LayerFillColorDefaultBrush"] = new SolidColorBrush(WithAlpha(palette.Surface, 196));
			dict["LayerFillColorAltBrush"] = new SolidColorBrush(palette.Surface);
			dict["CardBackgroundFillColorDefaultBrush"] = new SolidColorBrush(palette.Surface);
			dict["CardBackgroundFillColorSecondaryBrush"] = new SolidColorBrush(palette.SurfaceAlt);

			// Control fills
			dict["ControlFillColorDefaultBrush"] = new SolidColorBrush(WithAlpha(palette.Surface, 185));
			dict["ControlFillColorSecondaryBrush"] = new SolidColorBrush(WithAlpha(palette.Surface, 158));
			dict["ControlFillColorTertiaryBrush"] = new SolidColorBrush(WithAlpha(palette.Surface, 77));
			dict["ControlFillColorDisabledBrush"] = new SolidColorBrush(WithAlpha(palette.Surface, 77));
			dict["ControlFillColorTransparentBrush"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));

			// Subtle fills
			dict["SubtleFillColorTransparentBrush"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict["SubtleFillColorSecondaryBrush"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 15));
			dict["SubtleFillColorTertiaryBrush"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 10));
			dict["SubtleFillColorDisabledBrush"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));

			// Text fills
			dict["TextFillColorPrimaryBrush"] = new SolidColorBrush(palette.TextPrimary);
			dict["TextFillColorSecondaryBrush"] = new SolidColorBrush(palette.TextSecondary);
			dict["TextFillColorTertiaryBrush"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 102));
			dict["TextFillColorDisabledBrush"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 92));
			dict["TextFillColorInverseBrush"] = new SolidColorBrush(palette.TextOnAccent);

			// Strokes and dividers
			dict["ControlStrokeColorDefaultBrush"] = new SolidColorBrush(palette.Stroke);
			dict["ControlStrokeColorSecondaryBrush"] = new SolidColorBrush(palette.Stroke);
			dict["DividerStrokeColorDefaultBrush"] = new SolidColorBrush(palette.Stroke);
			dict["CardStrokeColorDefaultBrush"] = new SolidColorBrush(palette.Stroke);
			dict["CardStrokeColorDefaultSolidBrush"] = new SolidColorBrush(palette.Stroke);

			// Accent fills
			dict["SystemAccentColor"] = palette.Accent;
			dict["SystemAccentColorLight1"] = palette.AccentLight;
			dict["SystemAccentColorLight2"] = palette.AccentLight;
			dict["SystemAccentColorLight3"] = palette.AccentLight;
			dict["SystemAccentColorDark1"] = palette.Accent;
			dict["SystemAccentColorDark2"] = palette.Accent;
			dict["SystemAccentColorDark3"] = palette.Accent;
			dict["AccentFillColorDefaultBrush"] = new SolidColorBrush(palette.Accent);
			dict["AccentFillColorSecondaryBrush"] = new SolidColorBrush(WithAlpha(palette.Accent, 220));
			dict["AccentFillColorTertiaryBrush"] = new SolidColorBrush(WithAlpha(palette.Accent, 204));
			dict["AccentFillColorSelectedTextBackgroundBrush"] = new SolidColorBrush(palette.Accent);

			// Text on accent
			dict["TextOnAccentFillColorPrimaryBrush"] = new SolidColorBrush(palette.TextOnAccent);
			dict["TextOnAccentFillColorSecondaryBrush"] = new SolidColorBrush(WithAlpha(palette.TextOnAccent, 178));
			dict["TextOnAccentFillColorSelectedTextBrush"] = new SolidColorBrush(palette.TextOnAccent);

			// Accent text
			dict["AccentTextFillColorPrimaryBrush"] = new SolidColorBrush(palette.Accent);
			dict["AccentTextFillColorSecondaryBrush"] = new SolidColorBrush(palette.Accent);
			dict["AccentTextFillColorTertiaryBrush"] = new SolidColorBrush(palette.AccentLight);

			return dict;
		}
		private void RemoveOverride()
		{
			if (_overrideDictionary == null)
			{
				return;
			}

			Application.Current.Resources.MergedDictionaries.Remove(_overrideDictionary);
			_overrideDictionary = null;

			_logger.LogInformation("TheoryTheme override dictionary removed.");
		}
		private void ApplyRootBackground(Color color)
		{
			if (_rootElement is Panel rootPanel)
			{
				rootPanel.Background = new SolidColorBrush(color);
			}
		}
		private void ClearRootBackground()
		{
			if (_rootElement is Panel rootPanel)
			{
				rootPanel.Background = null;
			}
		}

		// Private Methods — Color Math
		private static (double h, double s, double l) RgbToHsl(byte r, byte g, byte b)
		{
			double rd = r / 255.0;
			double gd = g / 255.0;
			double bd = b / 255.0;

			double max = Math.Max(rd, Math.Max(gd, bd));
			double min = Math.Min(rd, Math.Min(gd, bd));
			double delta = max - min;

			double l = (max + min) / 2.0;
			double h = 0.0;
			double s = 0.0;

			if (delta > 0.0)
			{
				s = l > 0.5
					? delta / (2.0 - max - min)
					: delta / (max + min);

				if (max == rd)
				{
					h = ((gd - bd) / delta + (gd < bd ? 6.0 : 0.0)) / 6.0;
				}
				else if (max == gd)
				{
					h = ((bd - rd) / delta + 2.0) / 6.0;
				}
				else
				{
					h = ((rd - gd) / delta + 4.0) / 6.0;
				}
			}

			return (h * 360.0, s, l);
		}
		private static Color HslToColor(double h, double s, double l)
		{
			h /= 360.0;

			double r, g, b;

			if (s == 0.0)
			{
				r = g = b = l;
			}
			else
			{
				double q = l < 0.5 ? l * (1.0 + s) : l + s - (l * s);
				double p = (2.0 * l) - q;

				r = HueToRgb(p, q, h + (1.0 / 3.0));
				g = HueToRgb(p, q, h);
				b = HueToRgb(p, q, h - (1.0 / 3.0));
			}

			return Color.FromArgb(
				255,
				(byte)Math.Round(r * 255.0),
				(byte)Math.Round(g * 255.0),
				(byte)Math.Round(b * 255.0));
		}
		private static double HueToRgb(double p, double q, double t)
		{
			if (t < 0.0) t += 1.0;
			if (t > 1.0) t -= 1.0;
			if (t < 1.0 / 6.0) return p + ((q - p) * 6.0 * t);
			if (t < 1.0 / 2.0) return q;
			if (t < 2.0 / 3.0) return p + ((q - p) * ((2.0 / 3.0) - t) * 6.0);
			return p;
		}
		private static double GetLuminance(byte r, byte g, byte b)
		{
			double rd = r / 255.0;
			double gd = g / 255.0;
			double bd = b / 255.0;

			rd = rd <= 0.03928 ? rd / 12.92 : Math.Pow((rd + 0.055) / 1.055, 2.4);
			gd = gd <= 0.03928 ? gd / 12.92 : Math.Pow((gd + 0.055) / 1.055, 2.4);
			bd = bd <= 0.03928 ? bd / 12.92 : Math.Pow((bd + 0.055) / 1.055, 2.4);

			return (0.2126 * rd) + (0.7152 * gd) + (0.0722 * bd);
		}
		private static Color GetTextOnAccentColor(Color accent)
		{
			double luminance = GetLuminance(accent.R, accent.G, accent.B);

			return luminance > 0.40
				? Color.FromArgb(255, 20, 20, 20)
				: Color.FromArgb(255, 240, 239, 235);
		}
		private static Color WithAlpha(Color color, byte alpha)
		{
			return Color.FromArgb(alpha, color.R, color.G, color.B);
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
	}
}
