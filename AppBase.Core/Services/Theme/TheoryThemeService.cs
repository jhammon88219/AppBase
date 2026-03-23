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
		private bool _pageBackgroundOverrideSet;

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
		//public void Apply()
		//{
		//	Color background = ParseHex(_settingsService.Settings.TheoryThemeBackgroundColorHex);
		//	HarmonyMode harmonyMode = _settingsService.Settings.TheoryThemeHarmonyMode;

		//	TheoryColorPalette palette = BuildPalette(background, harmonyMode);
		//	CurrentPalette = palette;

		//	RemoveOverride();

		//	ResourceDictionary overrideDict = new ResourceDictionary();
		//	overrideDict.ThemeDictionaries["Light"] = BuildThemeDictionary(palette);
		//	overrideDict.ThemeDictionaries["Dark"] = BuildThemeDictionary(palette);

		//	Application.Current.Resources.MergedDictionaries.Add(overrideDict);
		//	_overrideDictionary = overrideDict;

		//	ApplyRootBackground(palette.Surface);

		//	_logger.LogInformation(
		//		"TheoryTheme applied. Background: {Background}, Harmony: {Harmony}, IsDark: {IsDark}",
		//		_settingsService.Settings.TheoryThemeBackgroundColorHex,
		//		harmonyMode,
		//		palette.IsDark);
		//}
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

			Application.Current.Resources.MergedDictionaries.Add(overrideDict);
			_overrideDictionary = overrideDict;

			// Root background = exact selected color (not Surface).
			// For full black input this was producing dark grey because Surface
			// always lifts lightness by at least 0.05–0.12.
			ApplyRootBackground(palette.Background);

			// ApplicationPageBackgroundThemeBrush is not reliably resolved from
			// ThemeDictionaries at the Page scope in WinUI3 — it falls through to
			// the system dark value, producing a mismatch with the nav pane.
			// Setting it directly on Application.Current.Resources guarantees it wins.
			Application.Current.Resources["ApplicationPageBackgroundThemeBrush"] = new SolidColorBrush(palette.Surface);
			_pageBackgroundOverrideSet = true;

			_logger.LogInformation(
				"TheoryTheme applied. Background: {Background}, Harmony: {Harmony}, IsDark: {IsDark}",
				_settingsService.Settings.TheoryThemeBackgroundColorHex,
				harmonyMode,
				palette.IsDark);
		}
		//public void Remove()
		//{
		//	RemoveOverride();
		//	ClearRootBackground();
		//	CurrentPalette = null;

		//	_logger.LogInformation("TheoryTheme removed.");
		//}

		// Private Methods — Palette Building
		public void Remove()
		{
			RemoveOverride();
			ClearRootBackground();
			CurrentPalette = null;

			if (_pageBackgroundOverrideSet)
			{
				Application.Current.Resources.Remove("ApplicationPageBackgroundThemeBrush");
				_pageBackgroundOverrideSet = false;
			}

			_logger.LogInformation("TheoryTheme removed.");
		}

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
		/// <summary>
		/// Builds a ResourceDictionary that overrides both the semantic alias layer
		/// (ControlFillColorDefaultBrush, etc.) and the control-specific layer
		/// (TextControlBackground, TabViewBackground, etc.) so that all WinUI 3 controls
		/// render with Theory palette colors instead of the Windows system theme colors.
		/// </summary>
		private static ResourceDictionary BuildThemeDictionary(TheoryColorPalette palette)
		{
			ResourceDictionary dict = new ResourceDictionary();

			// ── Pre-computed shared values ────────────────────────────────────────────────
			// TextBox and ComboBox share the same background/border logic, so compute
			// once and reference below rather than repeating the WithAlpha calls.
			Color inputBackgroundDisabled = WithAlpha(palette.Surface, 77);
			Color inputBorderDisabled = WithAlpha(palette.Stroke, 80);
			Color inputBackground = palette.SurfaceAlt;
			Color inputBackgroundHover = WithAlpha(palette.TextPrimary, 20);
			Color inputBackgroundFocused = palette.SurfaceAlt;
			Color inputBorder = WithAlpha(palette.TextPrimary, 55);
			Color inputBorderHover = WithAlpha(palette.TextPrimary, 80);

			// ── Semantic: Background and surface fills ────────────────────────────────────
			//dict["ApplicationPageBackgroundThemeBrush"] = new SolidColorBrush(palette.Surface);
			//dict["SolidBackgroundFillColorBaseBrush"] = new SolidColorBrush(palette.Surface);
			dict["ApplicationPageBackgroundThemeBrush"] = new SolidColorBrush(palette.Surface);  // was palette.Background
			dict["SolidBackgroundFillColorBaseBrush"] = new SolidColorBrush(palette.Surface);    // was palette.Background

			dict["SolidBackgroundFillColorSecondaryBrush"] = new SolidColorBrush(palette.Surface);
			dict["SolidBackgroundFillColorTertiaryBrush"] = new SolidColorBrush(palette.SurfaceAlt);
			dict["SolidBackgroundFillColorQuarternaryBrush"] = new SolidColorBrush(palette.SurfaceAlt);
			dict["LayerFillColorDefaultBrush"] = new SolidColorBrush(WithAlpha(palette.Surface, 196));
			dict["LayerFillColorAltBrush"] = new SolidColorBrush(palette.Surface);
			dict["CardBackgroundFillColorDefaultBrush"] = new SolidColorBrush(palette.Surface);
			dict["CardBackgroundFillColorSecondaryBrush"] = new SolidColorBrush(palette.SurfaceAlt);

			// ── Semantic: Control fills ───────────────────────────────────────────────────
			dict["ControlFillColorDefaultBrush"] = new SolidColorBrush(inputBackground);
			dict["ControlFillColorSecondaryBrush"] = new SolidColorBrush(WithAlpha(palette.Surface, 158));
			dict["ControlFillColorTertiaryBrush"] = new SolidColorBrush(WithAlpha(palette.Surface, 77));
			dict["ControlFillColorDisabledBrush"] = new SolidColorBrush(WithAlpha(palette.Surface, 77));
			dict["ControlFillColorTransparentBrush"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));

			// ── Semantic: Subtle fills ────────────────────────────────────────────────────
			dict["SubtleFillColorTransparentBrush"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict["SubtleFillColorSecondaryBrush"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 15));
			dict["SubtleFillColorTertiaryBrush"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 10));
			dict["SubtleFillColorDisabledBrush"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));

			// ── Semantic: Text fills ──────────────────────────────────────────────────────
			dict["TextFillColorPrimaryBrush"] = new SolidColorBrush(palette.TextPrimary);
			dict["TextFillColorSecondaryBrush"] = new SolidColorBrush(palette.TextSecondary);
			dict["TextFillColorTertiaryBrush"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 102));
			dict["TextFillColorDisabledBrush"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 92));
			dict["TextFillColorInverseBrush"] = new SolidColorBrush(palette.TextOnAccent);

			// ── Semantic: Strokes and dividers ────────────────────────────────────────────
			dict["ControlStrokeColorDefaultBrush"] = new SolidColorBrush(palette.Stroke);
			dict["ControlStrokeColorSecondaryBrush"] = new SolidColorBrush(palette.Stroke);
			dict["DividerStrokeColorDefaultBrush"] = new SolidColorBrush(palette.Stroke);
			dict["CardStrokeColorDefaultBrush"] = new SolidColorBrush(palette.Stroke);
			dict["CardStrokeColorDefaultSolidBrush"] = new SolidColorBrush(palette.Stroke);

			// ── Semantic: Accent fills ────────────────────────────────────────────────────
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

			// ── Semantic: Text on accent ──────────────────────────────────────────────────
			dict["TextOnAccentFillColorPrimaryBrush"] = new SolidColorBrush(palette.TextOnAccent);
			dict["TextOnAccentFillColorSecondaryBrush"] = new SolidColorBrush(WithAlpha(palette.TextOnAccent, 178));
			dict["TextOnAccentFillColorSelectedTextBrush"] = new SolidColorBrush(palette.TextOnAccent);

			// ── Semantic: Accent text ─────────────────────────────────────────────────────
			dict["AccentTextFillColorPrimaryBrush"] = new SolidColorBrush(palette.Accent);
			dict["AccentTextFillColorSecondaryBrush"] = new SolidColorBrush(palette.Accent);
			dict["AccentTextFillColorTertiaryBrush"] = new SolidColorBrush(palette.AccentLight);

			// ── Control-specific: TextBox / PasswordBox / AutoSuggestBox / NumberBox ──────
			// These controls define their own TextControl* resource keys and do NOT
			// simply delegate to the ControlFillColor* semantic layer above. Without
			// these overrides the controls render with standard Windows dark/light fills.
			dict["TextControlBackground"] = new SolidColorBrush(inputBackground);
			dict["TextControlBackgroundPointerOver"] = new SolidColorBrush(inputBackgroundHover);
			dict["TextControlBackgroundFocused"] = new SolidColorBrush(inputBackgroundFocused);
			dict["TextControlBackgroundDisabled"] = new SolidColorBrush(inputBackgroundDisabled);

			dict["TextControlBorderBrush"] = new SolidColorBrush(inputBorder);
			dict["TextControlBorderBrushPointerOver"] = new SolidColorBrush(inputBorderHover);
			dict["TextControlBorderBrushFocused"] = new SolidColorBrush(palette.Accent);
			dict["TextControlBorderBrushDisabled"] = new SolidColorBrush(inputBorderDisabled);

			dict["TextControlForeground"] = new SolidColorBrush(palette.TextPrimary);
			dict["TextControlForegroundPointerOver"] = new SolidColorBrush(palette.TextPrimary);
			dict["TextControlForegroundFocused"] = new SolidColorBrush(palette.TextPrimary);
			dict["TextControlForegroundDisabled"] = new SolidColorBrush(palette.TextSecondary);

			dict["TextControlHeaderForeground"] = new SolidColorBrush(palette.TextPrimary);
			dict["TextControlHeaderForegroundDisabled"] = new SolidColorBrush(palette.TextSecondary);

			dict["TextControlPlaceholderForeground"] = new SolidColorBrush(palette.TextSecondary);
			dict["TextControlPlaceholderForegroundPointerOver"] = new SolidColorBrush(palette.TextSecondary);
			dict["TextControlPlaceholderForegroundFocused"] = new SolidColorBrush(palette.TextSecondary);
			dict["TextControlPlaceholderForegroundDisabled"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 80));

			// TextControlSelectionHighlightColor takes a raw Color (not a Brush).
			dict["TextControlSelectionHighlightColor"] = WithAlpha(palette.Accent, 120);

			// Clear/reveal buttons inside TextBox / PasswordBox
			dict["TextControlButtonBackground"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict["TextControlButtonBackgroundPointerOver"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 15));
			dict["TextControlButtonBackgroundPressed"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 10));
			dict["TextControlButtonBorderBrush"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict["TextControlButtonBorderBrushPointerOver"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict["TextControlButtonBorderBrushPressed"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict["TextControlButtonForeground"] = new SolidColorBrush(palette.TextSecondary);
			dict["TextControlButtonForegroundPointerOver"] = new SolidColorBrush(palette.TextPrimary);
			dict["TextControlButtonForegroundPressed"] = new SolidColorBrush(palette.TextSecondary);

			// ── Control-specific: TabView ─────────────────────────────────────────────────
			// The tab strip and individual tab headers use their own TabView* keys.
			dict["TabViewBackground"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict["TabViewTopBorderBrush"] = new SolidColorBrush(palette.Stroke);

			// Unselected tab headers
			dict["TabViewItemHeaderBackground"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict["TabViewItemHeaderBackgroundPointerOver"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 15));
			dict["TabViewItemHeaderBackgroundPressed"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 10));

			// Selected tab header — use Background so it "punches through" the strip
			dict["TabViewItemHeaderBackgroundSelected"] = new SolidColorBrush(palette.Background);

			dict["TabViewItemHeaderForeground"] = new SolidColorBrush(palette.TextSecondary);
			dict["TabViewItemHeaderForegroundPointerOver"] = new SolidColorBrush(palette.TextPrimary);
			dict["TabViewItemHeaderForegroundPressed"] = new SolidColorBrush(palette.TextSecondary);
			dict["TabViewItemHeaderForegroundSelected"] = new SolidColorBrush(palette.TextPrimary);
			dict["TabViewItemHeaderForegroundDisabled"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 80));

			dict["TabViewItemHeaderBorderBrush"] = new SolidColorBrush(palette.Stroke);
			dict["TabViewItemHeaderBorderBrushSelected"] = new SolidColorBrush(palette.Stroke);

			// Close button inside tab headers
			dict["TabViewItemHeaderCloseButtonForeground"] = new SolidColorBrush(palette.TextSecondary);
			dict["TabViewItemHeaderCloseButtonForegroundPointerOver"] = new SolidColorBrush(palette.TextPrimary);
			dict["TabViewItemHeaderCloseButtonForegroundPressed"] = new SolidColorBrush(palette.TextSecondary);

			// Tab strip add / scroll buttons
			dict["TabViewButtonBackground"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict["TabViewButtonBackgroundPointerOver"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 15));
			dict["TabViewButtonBackgroundPressed"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 10));
			dict["TabViewButtonForeground"] = new SolidColorBrush(palette.TextSecondary);
			dict["TabViewButtonForegroundPointerOver"] = new SolidColorBrush(palette.TextPrimary);
			dict["TabViewButtonForegroundPressed"] = new SolidColorBrush(palette.TextSecondary);

			dict["TabViewItemSeparator"] = new SolidColorBrush(palette.Stroke);

			// ── Control-specific: ComboBox ────────────────────────────────────────────────
			dict["ComboBoxBackground"] = new SolidColorBrush(inputBackground);
			dict["ComboBoxBackgroundPointerOver"] = new SolidColorBrush(inputBackgroundHover);
			dict["ComboBoxBackgroundPressed"] = new SolidColorBrush(inputBackgroundFocused);
			dict["ComboBoxBackgroundDisabled"] = new SolidColorBrush(inputBackgroundDisabled);

			dict["ComboBoxBorderBrush"] = new SolidColorBrush(inputBorder);
			dict["ComboBoxBorderBrushPointerOver"] = new SolidColorBrush(inputBorderHover);
			dict["ComboBoxBorderBrushPressed"] = new SolidColorBrush(palette.Accent);
			dict["ComboBoxBorderBrushDisabled"] = new SolidColorBrush(inputBorderDisabled);

			dict["ComboBoxForeground"] = new SolidColorBrush(palette.TextPrimary);
			dict["ComboBoxForegroundDisabled"] = new SolidColorBrush(palette.TextSecondary);
			dict["ComboBoxForegroundFocused"] = new SolidColorBrush(palette.TextPrimary);

			dict["ComboBoxPlaceholderForeground"] = new SolidColorBrush(palette.TextSecondary);
			dict["ComboBoxPlaceholderForegroundFocused"] = new SolidColorBrush(palette.TextSecondary);

			dict["ComboBoxDropDownGlyphForeground"] = new SolidColorBrush(palette.TextSecondary);
			dict["ComboBoxEditableDropDownGlyphForeground"] = new SolidColorBrush(palette.TextSecondary);

			// Dropdown popup surface
			dict["ComboBoxDropDownBackground"] = new SolidColorBrush(palette.SurfaceAlt);
			dict["ComboBoxDropDownBorderBrush"] = new SolidColorBrush(palette.Stroke);
			dict["ComboBoxDropDownForeground"] = new SolidColorBrush(palette.TextPrimary);

			// Items inside the dropdown
			dict["ComboBoxItemForeground"] = new SolidColorBrush(palette.TextPrimary);
			dict["ComboBoxItemForegroundPointerOver"] = new SolidColorBrush(palette.TextPrimary);
			dict["ComboBoxItemForegroundPressed"] = new SolidColorBrush(palette.TextPrimary);
			dict["ComboBoxItemForegroundDisabled"] = new SolidColorBrush(palette.TextSecondary);
			dict["ComboBoxItemForegroundSelected"] = new SolidColorBrush(palette.TextPrimary);

			dict["ComboBoxItemBackground"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict["ComboBoxItemBackgroundPointerOver"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 12));
			dict["ComboBoxItemBackgroundPressed"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 18));
			dict["ComboBoxItemBackgroundSelected"] = new SolidColorBrush(WithAlpha(palette.Accent, 40));
			dict["ComboBoxItemBackgroundSelectedPointerOver"] = new SolidColorBrush(WithAlpha(palette.Accent, 55));
			dict["ComboBoxItemBackgroundSelectedPressed"] = new SolidColorBrush(WithAlpha(palette.Accent, 65));

			// ── Control-specific: NavigationView ──────────────────────────────────────────
			dict["NavigationViewDefaultPaneBackground"] = new SolidColorBrush(palette.Surface);
			dict["NavigationViewTopPaneBackground"] = new SolidColorBrush(palette.Surface);
			dict["NavigationViewExpandedPaneBackground"] = new SolidColorBrush(palette.Surface);

			dict["NavigationViewItemForeground"] = new SolidColorBrush(palette.TextPrimary);
			dict["NavigationViewItemForegroundPointerOver"] = new SolidColorBrush(palette.TextPrimary);
			dict["NavigationViewItemForegroundPressed"] = new SolidColorBrush(palette.TextPrimary);
			dict["NavigationViewItemForegroundSelected"] = new SolidColorBrush(palette.TextPrimary);
			dict["NavigationViewItemForegroundDisabled"] = new SolidColorBrush(palette.TextSecondary);
			dict["NavigationViewItemForegroundChecked"] = new SolidColorBrush(palette.TextPrimary);
			dict["NavigationViewItemForegroundCheckedPointerOver"] = new SolidColorBrush(palette.TextPrimary);
			dict["NavigationViewItemForegroundCheckedPressed"] = new SolidColorBrush(palette.TextPrimary);

			dict["NavigationViewItemBackground"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict["NavigationViewItemBackgroundPointerOver"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 12));
			dict["NavigationViewItemBackgroundPressed"] = new SolidColorBrush(WithAlpha(palette.TextPrimary, 18));
			dict["NavigationViewItemBackgroundSelected"] = new SolidColorBrush(WithAlpha(palette.Accent, 80));
			dict["NavigationViewItemBackgroundSelectedPointerOver"] = new SolidColorBrush(WithAlpha(palette.Accent, 95));
			dict["NavigationViewItemBackgroundSelectedPressed"] = new SolidColorBrush(WithAlpha(palette.Accent, 58));
			dict["NavigationViewItemBackgroundDisabled"] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));

			dict["NavigationViewSelectionIndicatorForeground"] = new SolidColorBrush(palette.Accent);

			//dict["NavigationViewItemRevealBackgroundSelected"] = new SolidColorBrush(WithAlpha(palette.Accent, 80));
			//dict["NavigationViewItemRevealBackgroundSelectedPointerOver"] = new SolidColorBrush(WithAlpha(palette.Accent, 95));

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
