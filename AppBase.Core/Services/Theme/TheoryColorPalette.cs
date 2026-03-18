using Windows.UI;

// 4. Added this file...

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Represents an immutable, fully-derived color palette produced by the TheoryTheme algorithm.
	/// Created by ITheoryThemeService from a user-chosen background color and harmony mode.
	/// Consumed by TheoryThemeService for resource injection and by SettingsViewModel for live previews.
	/// </summary>
	public class TheoryColorPalette
	{
		/// <summary>
		/// The user-chosen background color. Applied to the root panel.
		/// </summary>
		public Color Background { get; }

		/// <summary>
		/// First surface level — used for navigation pane, cards, and raised containers.
		/// Slightly lighter or darker than Background depending on polarity.
		/// </summary>
		public Color Surface { get; }

		/// <summary>
		/// Second surface level — used for flyouts, tooltips, and nested cards.
		/// A further step away from Background than Surface.
		/// </summary>
		public Color SurfaceAlt { get; }

		/// <summary>
		/// The derived accent color, calculated from Background using the chosen HarmonyMode.
		/// Applied to AccentButton, ToggleButton checked state, selection highlights, etc.
		/// </summary>
		public Color Accent { get; }

		/// <summary>
		/// A lighter variant of Accent for hover states and secondary accent uses.
		/// </summary>
		public Color AccentLight { get; }

		/// <summary>
		/// Primary text color. Pure white or near-black depending on polarity.
		/// </summary>
		public Color TextPrimary { get; }

		/// <summary>
		/// Secondary text color. Same hue as TextPrimary at reduced opacity.
		/// </summary>
		public Color TextSecondary { get; }

		/// <summary>
		/// Color used for text and icons rendered on top of an accent-colored background.
		/// Determined by Accent luminance — white or near-black for WCAG compliance.
		/// </summary>
		public Color TextOnAccent { get; }

		/// <summary>
		/// Color used for control borders and dividers.
		/// </summary>
		public Color Stroke { get; }

		/// <summary>
		/// Whether the palette resolved to dark polarity.
		/// True when Background luminance is below the threshold (~0.40).
		/// Drives the ElementTheme.Dark vs ElementTheme.Light decision in NativeThemeService.
		/// </summary>
		public bool IsDark { get; }

		/// <summary>
		/// The harmony mode that was used to derive this palette.
		/// </summary>
		public HarmonyMode HarmonyMode { get; }

		/// <summary>
		/// Creates a new TheoryColorPalette. Called exclusively by TheoryThemeService.
		/// </summary>
		public TheoryColorPalette(
			Color background,
			Color surface,
			Color surfaceAlt,
			Color accent,
			Color accentLight,
			Color textPrimary,
			Color textSecondary,
			Color textOnAccent,
			Color stroke,
			bool isDark,
			HarmonyMode harmonyMode)
		{
			Background = background;
			Surface = surface;
			SurfaceAlt = surfaceAlt;
			Accent = accent;
			AccentLight = accentLight;
			TextPrimary = textPrimary;
			TextSecondary = textSecondary;
			TextOnAccent = textOnAccent;
			Stroke = stroke;
			IsDark = isDark;
			HarmonyMode = harmonyMode;
		}
	}
}
