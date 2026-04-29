using AppBase.Core.Helpers;
using AppBase.Core.Services.Theme.Native;
using AppBase.Services.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;

namespace AppBase.Core.Services.Theme.Theory
{
	/// <summary>
	/// Derives a full color palette from a user-chosen background color using color theory,
	/// then injects it into WinUI 3 resources as brush overrides.
	/// All magic values are sourced from TheoryThemeTokens (mode-specific algorithm parameters),
	/// ThemeTokens (shared design constants), and ThemeResourceKeys (WinUI 3 key strings).
	/// </summary>
	public class TheoryThemeService : ITheoryThemeService
	{
		// Fields
		private readonly ILogger<TheoryThemeService> _logger;
		private readonly ISettingsService _settingsService;
		private FrameworkElement? _rootElement;
		private ResourceDictionary? _overrideDictionary;

		// Events
		public event EventHandler? ThemeChanged;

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
			Color background = ColorHelper.ParseHex(_settingsService.Settings.TheoryThemeBackgroundColorHex, Color.FromArgb(255, 26, 26, 46));

			HarmonyMode harmonyMode = _settingsService.Settings.TheoryThemeHarmonyMode;

			TheoryColorPalette palette = BuildPalette(background, harmonyMode);
			CurrentPalette = palette;

			RemoveOverride();

			ResourceDictionary overrideDict = new ResourceDictionary();
			overrideDict.ThemeDictionaries["Light"] = BuildThemeDictionary(palette);
			overrideDict.ThemeDictionaries["Dark"] = BuildThemeDictionary(palette);

			Application.Current.Resources.MergedDictionaries.Add(overrideDict);
			_overrideDictionary = overrideDict;

			ApplyRootBackground(palette.Background);

			_logger.LogInformation("TheoryTheme applied. Background: {Background}, Harmony: {Harmony}, IsDark: {IsDark}",
				                   _settingsService.Settings.TheoryThemeBackgroundColorHex,
				                   harmonyMode,
				                   palette.IsDark);

			ThemeChanged?.Invoke(this, EventArgs.Empty);
		}
		public void Remove()
		{
			RemoveOverride();
			ClearRootBackground();
			CurrentPalette = null;

			_logger.LogInformation("TheoryTheme removed.");

			ThemeChanged?.Invoke(this, EventArgs.Empty);
		}

		// Private Helpers
		/// Palette Building
		private static TheoryColorPalette BuildPalette(Color background, HarmonyMode harmonyMode)
		{
			(double h, double s, double l) = ColorHelper.RgbToHsl(background.R, background.G, background.B);
			double luminance = ColorHelper.GetLuminance(background.R, background.G, background.B);

			bool isDark = luminance < SharedThemeTokens.Luminance.PolarityThreshold;

			double lift = CalculateSurfaceLift(l, isDark);

			Color surface = isDark
				? ColorHelper.HslToColor(h, s, Math.Min(1.0, l + lift))
				: ColorHelper.HslToColor(h, s, Math.Max(0.0, l - lift));

			Color surfaceAlt = isDark
				? ColorHelper.HslToColor(h, s, Math.Min(1.0, l + (lift * TheoryThemeTokens.Surface.AltLiftMultiplier)))
				: ColorHelper.HslToColor(h, s, Math.Max(0.0, l - (lift * TheoryThemeTokens.Surface.AltLiftMultiplier)));

			Color accent = DeriveAccent(h, s, l, harmonyMode);
			Color accentLight = DeriveAccentLight(accent, isDark);

			Color textPrimary = isDark
				? Color.FromArgb(255, 240, 239, 235)
				: Color.FromArgb(255, 20, 20, 20);

			Color textSecondary = isDark
				? Color.FromArgb(SharedThemeTokens.Text.AlphaSecondaryDark, 240, 239, 235)
				: Color.FromArgb(SharedThemeTokens.Text.AlphaSecondaryLight, 20, 20, 20);

			Color textOnAccent = ColorHelper.GetTextOnColor(accent);

			Color stroke = isDark
				? Color.FromArgb(SharedThemeTokens.Stroke.AlphaDark, 255, 255, 255)
				: Color.FromArgb(SharedThemeTokens.Stroke.AlphaLight, 0, 0, 0);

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
				if (lightness < TheoryThemeTokens.Surface.LightnessThresholdDeepest) return TheoryThemeTokens.Surface.LiftDarkDeepest;
				if (lightness < TheoryThemeTokens.Surface.LightnessThresholdDeep) return TheoryThemeTokens.Surface.LiftDarkDeep;
				if (lightness < TheoryThemeTokens.Surface.LightnessThresholdMid) return TheoryThemeTokens.Surface.LiftDarkMid;
				return TheoryThemeTokens.Surface.LiftDarkShallow;
			}

			return TheoryThemeTokens.Surface.LiftLight;
		}
		private static Color DeriveAccent(double h, double s, double l, HarmonyMode harmonyMode)
		{
			double accentHue;
			double accentSaturation;
			double accentLightness = TheoryThemeTokens.Accent.DefaultLightness;

			switch (harmonyMode)
			{
				case HarmonyMode.Complementary:
					accentHue = (h + 180.0) % 360.0;
					accentSaturation = Math.Max(
						TheoryThemeTokens.Accent.ComplementarySaturationMin,
						Math.Min(
							TheoryThemeTokens.Accent.ComplementarySaturationMax,
							s < TheoryThemeTokens.Accent.LowSaturationThreshold
								? TheoryThemeTokens.Accent.ComplementarySaturationFallback
								: s));
					break;

				case HarmonyMode.SplitComplementary:
					accentHue = (h + TheoryThemeTokens.Accent.SplitComplementaryHueOffset) % 360.0;
					accentSaturation = Math.Max(
						TheoryThemeTokens.Accent.SplitComplementarySaturationMin,
						Math.Min(
							TheoryThemeTokens.Accent.SplitComplementarySaturationMax,
							s < TheoryThemeTokens.Accent.LowSaturationThreshold
								? TheoryThemeTokens.Accent.SplitComplementarySaturationFallback
								: s));
					break;

				case HarmonyMode.Monochromatic:
					accentHue = h;
					accentSaturation = Math.Min(1.0, s + TheoryThemeTokens.Accent.MonochromaticSaturationBoost);
					accentLightness = l > TheoryThemeTokens.Accent.MonochromaticLightnessPivot
						? TheoryThemeTokens.Accent.MonochromaticLightnessOnLight
						: TheoryThemeTokens.Accent.MonochromaticLightnessOnDark;
					break;

				default:
					accentHue = (h + 180.0) % 360.0;
					accentSaturation = Math.Max(
						TheoryThemeTokens.Accent.ComplementarySaturationMin,
						Math.Min(
							TheoryThemeTokens.Accent.ComplementarySaturationMax,
							s < TheoryThemeTokens.Accent.LowSaturationThreshold
								? TheoryThemeTokens.Accent.ComplementarySaturationFallback
								: s));
					break;
			}

			return ColorHelper.HslToColor(accentHue, accentSaturation, accentLightness);
		}
		private static Color DeriveAccentLight(Color accent, bool isDark)
		{
			(double h, double s, double l) = ColorHelper.RgbToHsl(accent.R, accent.G, accent.B);

			double newL = isDark
				? Math.Min(1.0, l + TheoryThemeTokens.Accent.AccentLightLiftDark)
				: Math.Max(0.0, l - TheoryThemeTokens.Accent.AccentLightLiftLight);

			return ColorHelper.HslToColor(h, s, newL);
		}
		/// Resource Injection
		private static ResourceDictionary BuildThemeDictionary(TheoryColorPalette palette)
		{
			ResourceDictionary dict = new ResourceDictionary();

			// ── Pre-computed shared input values ──────────────────────────────────────
			Color inputBackgroundDisabled = ColorHelper.WithAlpha(palette.Surface, SharedThemeTokens.Input.AlphaBackgroundDisabled);
			Color inputBorderDisabled = ColorHelper.WithAlpha(palette.Stroke, SharedThemeTokens.Input.AlphaBorderDisabled);
			Color inputBackground = palette.SurfaceAlt;
			Color inputBackgroundHover = ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.Input.AlphaBackgroundHover);
			Color inputBackgroundFocused = palette.SurfaceAlt;
			Color inputBorder = ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.Input.AlphaBorderNormal);
			Color inputBorderHover = ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.Input.AlphaBorderHover);

			// ── Semantic: Background and surface fills ────────────────────────────────
			dict[NativeThemeResourceKeys.BackgroundFills.ApplicationPageBackground] = new SolidColorBrush(palette.Background);
			dict[NativeThemeResourceKeys.BackgroundFills.SolidBase] = new SolidColorBrush(palette.Background);
			dict[NativeThemeResourceKeys.BackgroundFills.SolidSecondary] = new SolidColorBrush(palette.Surface);
			dict[NativeThemeResourceKeys.BackgroundFills.SolidTertiary] = new SolidColorBrush(palette.SurfaceAlt);
			dict[NativeThemeResourceKeys.BackgroundFills.SolidQuarternary] = new SolidColorBrush(palette.SurfaceAlt);
			dict[NativeThemeResourceKeys.BackgroundFills.LayerDefault] = new SolidColorBrush(ColorHelper.WithAlpha(palette.Surface, TheoryThemeTokens.Surface.AlphaLayerDefault));
			dict[NativeThemeResourceKeys.BackgroundFills.LayerAlt] = new SolidColorBrush(palette.Surface);
			dict[NativeThemeResourceKeys.BackgroundFills.CardDefault] = new SolidColorBrush(palette.Surface);
			dict[NativeThemeResourceKeys.BackgroundFills.CardSecondary] = new SolidColorBrush(palette.SurfaceAlt);

			// ── Semantic: Control fills ───────────────────────────────────────────────
			dict[NativeThemeResourceKeys.ControlFills.Default] = new SolidColorBrush(inputBackground);
			dict[NativeThemeResourceKeys.ControlFills.Secondary] = new SolidColorBrush(ColorHelper.WithAlpha(palette.Surface, TheoryThemeTokens.Surface.AlphaControlSecondary));
			dict[NativeThemeResourceKeys.ControlFills.Tertiary] = new SolidColorBrush(ColorHelper.WithAlpha(palette.Surface, TheoryThemeTokens.Surface.AlphaControlTertiary));
			dict[NativeThemeResourceKeys.ControlFills.Disabled] = new SolidColorBrush(ColorHelper.WithAlpha(palette.Surface, TheoryThemeTokens.Surface.AlphaControlTertiary));
			dict[NativeThemeResourceKeys.ControlFills.Transparent] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));

			// ── Semantic: Subtle fills ────────────────────────────────────────────────
			dict[NativeThemeResourceKeys.SubtleFills.Transparent] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict[NativeThemeResourceKeys.SubtleFills.Secondary] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.SubtleFill.AlphaSecondary));
			dict[NativeThemeResourceKeys.SubtleFills.Tertiary] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.SubtleFill.AlphaTertiary));
			dict[NativeThemeResourceKeys.SubtleFills.Disabled] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));

			// ── Semantic: Text fills ──────────────────────────────────────────────────
			dict[NativeThemeResourceKeys.TextFills.Primary] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.TextFills.Secondary] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.TextFills.Tertiary] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.Text.AlphaTertiary));
			dict[NativeThemeResourceKeys.TextFills.Disabled] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.Text.AlphaDisabled));
			dict[NativeThemeResourceKeys.TextFills.Inverse] = new SolidColorBrush(palette.TextOnAccent);

			// ── Semantic: Strokes and dividers ────────────────────────────────────────
			dict[NativeThemeResourceKeys.Strokes.ControlDefault] = new SolidColorBrush(palette.Stroke);
			dict[NativeThemeResourceKeys.Strokes.ControlSecondary] = new SolidColorBrush(palette.Stroke);
			dict[NativeThemeResourceKeys.Strokes.DividerDefault] = new SolidColorBrush(palette.Stroke);
			dict[NativeThemeResourceKeys.Strokes.CardDefault] = new SolidColorBrush(palette.Stroke);
			dict[NativeThemeResourceKeys.Strokes.CardDefaultSolid] = new SolidColorBrush(palette.Stroke);

			// ── Semantic: Accent fills ────────────────────────────────────────────────
			dict[NativeThemeResourceKeys.SystemAccentColors.SystemAccentColor] = palette.Accent;
			dict[NativeThemeResourceKeys.SystemAccentColors.Light1] = palette.AccentLight;
			dict[NativeThemeResourceKeys.SystemAccentColors.Light2] = palette.AccentLight;
			dict[NativeThemeResourceKeys.SystemAccentColors.Light3] = palette.AccentLight;
			dict[NativeThemeResourceKeys.SystemAccentColors.Dark1] = palette.Accent;
			dict[NativeThemeResourceKeys.SystemAccentColors.Dark2] = palette.Accent;
			dict[NativeThemeResourceKeys.SystemAccentColors.Dark3] = palette.Accent;
			dict[NativeThemeResourceKeys.AccentFills.Default] = new SolidColorBrush(palette.Accent);
			dict[NativeThemeResourceKeys.AccentFills.Secondary] = new SolidColorBrush(ColorHelper.WithAlpha(palette.Accent, TheoryThemeTokens.Accent.AlphaFillSecondary));
			dict[NativeThemeResourceKeys.AccentFills.Tertiary] = new SolidColorBrush(ColorHelper.WithAlpha(palette.Accent, TheoryThemeTokens.Accent.AlphaFillTertiary));
			dict[NativeThemeResourceKeys.AccentFills.SelectedTextBackground] = new SolidColorBrush(palette.Accent);

			// ── Semantic: Text on accent ──────────────────────────────────────────────
			dict[NativeThemeResourceKeys.TextOnAccent.Primary] = new SolidColorBrush(palette.TextOnAccent);
			dict[NativeThemeResourceKeys.TextOnAccent.Secondary] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextOnAccent, SharedThemeTokens.Text.AlphaOnAccentSecondary));
			dict[NativeThemeResourceKeys.TextOnAccent.SelectedText] = new SolidColorBrush(palette.TextOnAccent);

			// ── Semantic: Accent text ─────────────────────────────────────────────────
			dict[NativeThemeResourceKeys.AccentText.Primary] = new SolidColorBrush(palette.Accent);
			dict[NativeThemeResourceKeys.AccentText.Secondary] = new SolidColorBrush(palette.Accent);
			dict[NativeThemeResourceKeys.AccentText.Tertiary] = new SolidColorBrush(palette.AccentLight);

			// ── Control-specific: TextBox / PasswordBox / AutoSuggestBox / NumberBox ──
			dict[NativeThemeResourceKeys.TextControl.Background] = new SolidColorBrush(inputBackground);
			dict[NativeThemeResourceKeys.TextControl.BackgroundPointerOver] = new SolidColorBrush(inputBackgroundHover);
			dict[NativeThemeResourceKeys.TextControl.BackgroundFocused] = new SolidColorBrush(inputBackgroundFocused);
			dict[NativeThemeResourceKeys.TextControl.BackgroundDisabled] = new SolidColorBrush(inputBackgroundDisabled);
			dict[NativeThemeResourceKeys.TextControl.BorderBrush] = new SolidColorBrush(inputBorder);
			dict[NativeThemeResourceKeys.TextControl.BorderBrushPointerOver] = new SolidColorBrush(inputBorderHover);
			dict[NativeThemeResourceKeys.TextControl.BorderBrushFocused] = new SolidColorBrush(palette.Accent);
			dict[NativeThemeResourceKeys.TextControl.BorderBrushDisabled] = new SolidColorBrush(inputBorderDisabled);
			dict[NativeThemeResourceKeys.TextControl.Foreground] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.TextControl.ForegroundPointerOver] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.TextControl.ForegroundFocused] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.TextControl.ForegroundDisabled] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.TextControl.HeaderForeground] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.TextControl.HeaderForegroundDisabled] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.TextControl.PlaceholderForeground] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.TextControl.PlaceholderForegroundPointerOver] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.TextControl.PlaceholderForegroundFocused] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.TextControl.PlaceholderForegroundDisabled] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.Text.AlphaPlaceholderDisabled));
			dict[NativeThemeResourceKeys.TextControl.SelectionHighlightColor] = ColorHelper.WithAlpha(palette.Accent, TheoryThemeTokens.Accent.AlphaSelectionHighlight);
			dict[NativeThemeResourceKeys.TextControl.ButtonBackground] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict[NativeThemeResourceKeys.TextControl.ButtonBackgroundPointerOver] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.InteractionFill.AlphaHover));
			dict[NativeThemeResourceKeys.TextControl.ButtonBackgroundPressed] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.InteractionFill.AlphaPressed));
			dict[NativeThemeResourceKeys.TextControl.ButtonBorderBrush] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict[NativeThemeResourceKeys.TextControl.ButtonBorderBrushPointerOver] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict[NativeThemeResourceKeys.TextControl.ButtonBorderBrushPressed] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict[NativeThemeResourceKeys.TextControl.ButtonForeground] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.TextControl.ButtonForegroundPointerOver] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.TextControl.ButtonForegroundPressed] = new SolidColorBrush(palette.TextSecondary);

			// ── Control-specific: TabView ─────────────────────────────────────────────
			dict[NativeThemeResourceKeys.TabView.Background] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict[NativeThemeResourceKeys.TabView.TopBorderBrush] = new SolidColorBrush(palette.Stroke);
			dict[NativeThemeResourceKeys.TabView.ItemHeaderBackground] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict[NativeThemeResourceKeys.TabView.ItemHeaderBackgroundPointerOver] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.InteractionFill.AlphaHover));
			dict[NativeThemeResourceKeys.TabView.ItemHeaderBackgroundPressed] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.InteractionFill.AlphaPressed));
			dict[NativeThemeResourceKeys.TabView.ItemHeaderBackgroundSelected] = new SolidColorBrush(palette.Background);
			dict[NativeThemeResourceKeys.TabView.ItemHeaderForeground] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.TabView.ItemHeaderForegroundPointerOver] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.TabView.ItemHeaderForegroundPressed] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.TabView.ItemHeaderForegroundSelected] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.TabView.ItemHeaderForegroundDisabled] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.Text.AlphaPlaceholderDisabled));
			dict[NativeThemeResourceKeys.TabView.ItemHeaderBorderBrush] = new SolidColorBrush(palette.Stroke);
			dict[NativeThemeResourceKeys.TabView.ItemHeaderBorderBrushSelected] = new SolidColorBrush(palette.Stroke);
			dict[NativeThemeResourceKeys.TabView.ItemHeaderCloseButtonForeground] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.TabView.ItemHeaderCloseButtonForegroundPointerOver] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.TabView.ItemHeaderCloseButtonForegroundPressed] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.TabView.ButtonBackground] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict[NativeThemeResourceKeys.TabView.ButtonBackgroundPointerOver] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.InteractionFill.AlphaHover));
			dict[NativeThemeResourceKeys.TabView.ButtonBackgroundPressed] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.InteractionFill.AlphaPressed));
			dict[NativeThemeResourceKeys.TabView.ButtonForeground] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.TabView.ButtonForegroundPointerOver] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.TabView.ButtonForegroundPressed] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.TabView.ItemSeparator] = new SolidColorBrush(palette.Stroke);

			// ── Control-specific: ComboBox ────────────────────────────────────────────
			dict[NativeThemeResourceKeys.ComboBox.Background] = new SolidColorBrush(inputBackground);
			dict[NativeThemeResourceKeys.ComboBox.BackgroundPointerOver] = new SolidColorBrush(inputBackgroundHover);
			dict[NativeThemeResourceKeys.ComboBox.BackgroundPressed] = new SolidColorBrush(inputBackgroundFocused);
			dict[NativeThemeResourceKeys.ComboBox.BackgroundDisabled] = new SolidColorBrush(inputBackgroundDisabled);
			dict[NativeThemeResourceKeys.ComboBox.BorderBrush] = new SolidColorBrush(inputBorder);
			dict[NativeThemeResourceKeys.ComboBox.BorderBrushPointerOver] = new SolidColorBrush(inputBorderHover);
			dict[NativeThemeResourceKeys.ComboBox.BorderBrushPressed] = new SolidColorBrush(palette.Accent);
			dict[NativeThemeResourceKeys.ComboBox.BorderBrushDisabled] = new SolidColorBrush(inputBorderDisabled);
			dict[NativeThemeResourceKeys.ComboBox.Foreground] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.ComboBox.ForegroundDisabled] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.ComboBox.ForegroundFocused] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.ComboBox.PlaceholderForeground] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.ComboBox.PlaceholderForegroundFocused] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.ComboBox.DropDownGlyphForeground] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.ComboBox.EditableDropDownGlyphForeground] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.ComboBox.DropDownBackground] = new SolidColorBrush(palette.SurfaceAlt);
			dict[NativeThemeResourceKeys.ComboBox.DropDownBorderBrush] = new SolidColorBrush(palette.Stroke);
			dict[NativeThemeResourceKeys.ComboBox.DropDownForeground] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.ComboBox.ItemForeground] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.ComboBox.ItemForegroundPointerOver] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.ComboBox.ItemForegroundPressed] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.ComboBox.ItemForegroundDisabled] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.ComboBox.ItemForegroundSelected] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.ComboBox.ItemBackground] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict[NativeThemeResourceKeys.ComboBox.ItemBackgroundPointerOver] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.InteractionFill.AlphaHoverSubtle));
			dict[NativeThemeResourceKeys.ComboBox.ItemBackgroundPressed] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.InteractionFill.AlphaPressedSubtle));
			dict[NativeThemeResourceKeys.ComboBox.ItemBackgroundSelected] = new SolidColorBrush(ColorHelper.WithAlpha(palette.Accent, TheoryThemeTokens.Accent.AlphaComboSelected));
			dict[NativeThemeResourceKeys.ComboBox.ItemBackgroundSelectedPointerOver] = new SolidColorBrush(ColorHelper.WithAlpha(palette.Accent, TheoryThemeTokens.Accent.AlphaComboSelectedHover));
			dict[NativeThemeResourceKeys.ComboBox.ItemBackgroundSelectedPressed] = new SolidColorBrush(ColorHelper.WithAlpha(palette.Accent, TheoryThemeTokens.Accent.AlphaComboSelectedPressed));

			// ── Control-specific: NavigationView ──────────────────────────────────────
			dict[NativeThemeResourceKeys.NavigationView.DefaultPaneBackground] = new SolidColorBrush(palette.Background);
			dict[NativeThemeResourceKeys.NavigationView.TopPaneBackground] = new SolidColorBrush(palette.Background);
			dict[NativeThemeResourceKeys.NavigationView.ExpandedPaneBackground] = new SolidColorBrush(palette.Background);
			dict[NativeThemeResourceKeys.NavigationView.ItemForeground] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.NavigationView.ItemForegroundPointerOver] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.NavigationView.ItemForegroundPressed] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.NavigationView.ItemForegroundSelected] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.NavigationView.ItemForegroundDisabled] = new SolidColorBrush(palette.TextSecondary);
			dict[NativeThemeResourceKeys.NavigationView.ItemForegroundChecked] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.NavigationView.ItemForegroundCheckedPointerOver] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.NavigationView.ItemForegroundCheckedPressed] = new SolidColorBrush(palette.TextPrimary);
			dict[NativeThemeResourceKeys.NavigationView.ItemBackground] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict[NativeThemeResourceKeys.NavigationView.ItemBackgroundPointerOver] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.InteractionFill.AlphaHoverSubtle));
			dict[NativeThemeResourceKeys.NavigationView.ItemBackgroundPressed] = new SolidColorBrush(ColorHelper.WithAlpha(palette.TextPrimary, SharedThemeTokens.InteractionFill.AlphaPressedSubtle));
			dict[NativeThemeResourceKeys.NavigationView.ItemBackgroundSelected] = new SolidColorBrush(ColorHelper.WithAlpha(palette.Accent, TheoryThemeTokens.Accent.AlphaNavSelected));
			dict[NativeThemeResourceKeys.NavigationView.ItemBackgroundSelectedPointerOver] = new SolidColorBrush(ColorHelper.WithAlpha(palette.Accent, TheoryThemeTokens.Accent.AlphaNavSelectedHover));
			dict[NativeThemeResourceKeys.NavigationView.ItemBackgroundSelectedPressed] = new SolidColorBrush(ColorHelper.WithAlpha(palette.Accent, TheoryThemeTokens.Accent.AlphaNavSelectedPressed));
			dict[NativeThemeResourceKeys.NavigationView.ItemBackgroundDisabled] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
			dict[NativeThemeResourceKeys.NavigationView.SelectionIndicatorForeground] = new SolidColorBrush(palette.Accent);
			dict[NativeThemeResourceKeys.NavigationView.ContentBackground] = new SolidColorBrush(palette.Background);
			dict[NativeThemeResourceKeys.NavigationView.ContentGridBorderBrush] = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));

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
	}
}
