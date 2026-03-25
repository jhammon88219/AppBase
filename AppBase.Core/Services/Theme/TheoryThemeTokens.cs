namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Algorithm parameters specific to the TheoryTheme palette derivation system.
	/// Adjust values here to tune how TheoryTheme generates surfaces, accents,
	/// and accent variants from a user-chosen background color.
	/// For shared design constants, see ThemeTokens.
	/// For WinUI 3 resource key strings, see ThemeResourceKeys.
	/// </summary>
	public static class TheoryThemeTokens
	{
		// ── Surface ───────────────────────────────────────────────────────────────────
		/// <summary>
		/// Constants governing the surface hierarchy lift amounts used to derive
		/// Surface and SurfaceAlt from the background color.
		/// </summary>
		public static class Surface
		{
			/// <summary>
			/// Background lightness below this value uses LiftDarkDeepest in dark mode.
			/// </summary>
			public const double LightnessThresholdDeepest = 0.10;
			/// <summary>
			/// Background lightness below this value uses LiftDarkDeep in dark mode.
			/// </summary>
			public const double LightnessThresholdDeep = 0.20;
			/// <summary>
			/// Background lightness below this value uses LiftDarkMid in dark mode.
			/// </summary>
			public const double LightnessThresholdMid = 0.35;




			/// <summary>
			/// Lift applied to Surface in dark mode when background lightness is below 0.10.
			/// </summary>
			public const double LiftDarkDeepest = 0.12;
			/// <summary>
			/// Lift applied to Surface in dark mode when background lightness is below 0.20.
			/// </summary>
			public const double LiftDarkDeep = 0.09;
			/// <summary>
			/// Lift applied to Surface in dark mode when background lightness is below 0.35.
			/// </summary>
			public const double LiftDarkMid = 0.07;
			/// <summary>
			/// Lift applied to Surface in dark mode for all other lightness values.
			/// </summary>
			public const double LiftDarkShallow = 0.05;
			/// <summary>
			/// Lift applied to Surface in light mode for all lightness values.
			/// </summary>
			public const double LiftLight = 0.04;
			/// <summary>
			/// Multiplier applied to the base lift to derive SurfaceAlt from background.
			/// </summary>
			public const double AltLiftMultiplier = 1.7;

			// Surface-derived fill alphas
			/// <summary>Alpha for LayerFillColorDefaultBrush.</summary>
			public const byte AlphaLayerDefault = 196;
			/// <summary>Alpha for ControlFillColorSecondaryBrush.</summary>
			public const byte AlphaControlSecondary = 158;
			/// <summary>Alpha for ControlFillColorTertiaryBrush and ControlFillColorDisabledBrush.</summary>
			public const byte AlphaControlTertiary = 77;
		}
		// ── Accent ────────────────────────────────────────────────────────────────────
		/// <summary>
		/// Constants governing accent color derivation from the background hue,
		/// and alpha values for accent-derived brushes in the TheoryTheme dictionary.
		/// </summary>
		public static class Accent
		{
			/// <summary>
			/// Fixed lightness used when deriving Complementary and SplitComplementary accents.
			/// </summary>
			public const double DefaultLightness = 0.55;
			/// <summary>
			/// Background lightness above this value uses MonochromaticLightnessOnLight
			/// rather than MonochromaticLightnessOnDark for Monochromatic accent derivation.
			/// </summary>
			public const double MonochromaticLightnessPivot = 0.50;
			/// <summary>Minimum saturation clamp for Complementary accent derivation.</summary>
			public const double ComplementarySaturationMin = 0.55;
			/// <summary>Maximum saturation clamp for Complementary accent derivation.</summary>
			public const double ComplementarySaturationMax = 0.85;
			/// <summary>Fallback saturation for Complementary when source saturation is low.</summary>
			public const double ComplementarySaturationFallback = 0.75;
			/// <summary>Minimum saturation clamp for SplitComplementary accent derivation.</summary>
			public const double SplitComplementarySaturationMin = 0.55;
			/// <summary>Maximum saturation clamp for SplitComplementary accent derivation.</summary>
			public const double SplitComplementarySaturationMax = 0.80;
			/// <summary>Fallback saturation for SplitComplementary when source saturation is low.</summary>
			public const double SplitComplementarySaturationFallback = 0.70;
			/// <summary>Hue offset in degrees for SplitComplementary accent derivation.</summary>
			public const double SplitComplementaryHueOffset = 150.0;
			/// <summary>Saturation boost applied in Monochromatic accent derivation.</summary>
			public const double MonochromaticSaturationBoost = 0.15;
			/// <summary>Lightness used for Monochromatic accent when background is light.</summary>
			public const double MonochromaticLightnessOnLight = 0.35;
			/// <summary>Lightness used for Monochromatic accent when background is dark.</summary>
			public const double MonochromaticLightnessOnDark = 0.72;
			/// <summary>Source saturation below this value triggers the fallback saturation.</summary>
			public const double LowSaturationThreshold = 0.20;
			/// <summary>Lightness lift applied to AccentLight in dark mode.</summary>
			public const double AccentLightLiftDark = 0.15;
			/// <summary>Lightness reduction applied to AccentLight in light mode.</summary>
			public const double AccentLightLiftLight = 0.12;

			// Accent-derived brush alphas
			/// <summary>Alpha for AccentFillColorSecondaryBrush.</summary>
			public const byte AlphaFillSecondary = 220;
			/// <summary>Alpha for AccentFillColorTertiaryBrush.</summary>
			public const byte AlphaFillTertiary = 204;
			/// <summary>Alpha for TextControlSelectionHighlightColor.</summary>
			public const byte AlphaSelectionHighlight = 120;
			/// <summary>Alpha for NavigationViewItemBackgroundSelected.</summary>
			public const byte AlphaNavSelected = 80;
			/// <summary>Alpha for NavigationViewItemBackgroundSelectedPointerOver.</summary>
			public const byte AlphaNavSelectedHover = 95;
			/// <summary>Alpha for NavigationViewItemBackgroundSelectedPressed.</summary>
			public const byte AlphaNavSelectedPressed = 58;
			/// <summary>Alpha for ComboBoxItemBackgroundSelected.</summary>
			public const byte AlphaComboSelected = 40;
			/// <summary>Alpha for ComboBoxItemBackgroundSelectedPointerOver.</summary>
			public const byte AlphaComboSelectedHover = 55;
			/// <summary>Alpha for ComboBoxItemBackgroundSelectedPressed.</summary>
			public const byte AlphaComboSelectedPressed = 65;
		}
	}
}
