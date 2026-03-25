namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Shared design constants that apply across all theme modes.
	/// These are design decisions — adjust values here to tune the overall
	/// design language without affecting any mode-specific algorithm parameters.
	/// </summary>
	public static class SharedThemeTokens
	{
		// ── Luminance ─────────────────────────────────────────────────────────────────
		/// <summary>
		/// Constants governing the WCAG luminance threshold used to determine
		/// dark vs light polarity for a given color.
		/// </summary>
		public static class Luminance
		{
			/// <summary>
			/// Colors with luminance below this value are treated as dark polarity.
			/// Used by ColorHelper.GetTextOnColor and all theme palette derivation.
			/// </summary>
			public const double PolarityThreshold = 0.40;
		}
		// ── Text ──────────────────────────────────────────────────────────────────────
		/// <summary>
		/// Alpha values for text fill brushes.
		/// </summary>
		public static class Text
		{
			/// <summary>Alpha for secondary text in dark mode.</summary>
			public const byte AlphaSecondaryDark = 160;
			/// <summary>Alpha for secondary text in light mode.</summary>
			public const byte AlphaSecondaryLight = 153;
			/// <summary>Alpha for tertiary text.</summary>
			public const byte AlphaTertiary = 102;
			/// <summary>Alpha for disabled text.</summary>
			public const byte AlphaDisabled = 92;
			/// <summary>Alpha for secondary text rendered on an accent-colored background.</summary>
			public const byte AlphaOnAccentSecondary = 178;
			/// <summary>Alpha for placeholder text in a disabled input.</summary>
			public const byte AlphaPlaceholderDisabled = 80;
		}
		// ── Stroke ────────────────────────────────────────────────────────────────────
		/// <summary>
		/// Alpha values for stroke and border brushes.
		/// </summary>
		public static class Stroke
		{
			/// <summary>Alpha for strokes in dark mode (white base color).</summary>
			public const byte AlphaDark = 31;
			/// <summary>Alpha for strokes in light mode (black base color).</summary>
			public const byte AlphaLight = 26;
		}
		// ── SubtleFill ────────────────────────────────────────────────────────────────
		/// <summary>
		/// Alpha values for subtle fill brushes derived from the primary text color.
		/// </summary>
		public static class SubtleFill
		{
			/// <summary>Alpha for SubtleFillColorSecondaryBrush.</summary>
			public const byte AlphaSecondary = 15;
			/// <summary>Alpha for SubtleFillColorTertiaryBrush.</summary>
			public const byte AlphaTertiary = 10;
		}
		// ── InteractionFill ───────────────────────────────────────────────────────────
		/// <summary>
		/// Alpha values for hover and pressed interaction fills derived from the primary text color.
		/// Used by NavigationView items, ComboBox items, TextBox buttons, and tab headers.
		/// </summary>
		public static class InteractionFill
		{
			/// <summary>Alpha for pointer-over fills on buttons and tab headers.</summary>
			public const byte AlphaHover = 15;
			/// <summary>Alpha for pointer-over fills on list items and nav items.</summary>
			public const byte AlphaHoverSubtle = 12;
			/// <summary>Alpha for pressed fills on buttons and tab headers.</summary>
			public const byte AlphaPressed = 10;
			/// <summary>Alpha for pressed fills on list items and nav items.</summary>
			public const byte AlphaPressedSubtle = 18;
		}
		// ── Input ─────────────────────────────────────────────────────────────────────
		/// <summary>
		/// Alpha values for input control backgrounds and borders across all states.
		/// Applies to TextBox, PasswordBox, AutoSuggestBox, NumberBox, and ComboBox.
		/// </summary>
		public static class Input
		{
			/// <summary>Alpha for disabled input background.</summary>
			public const byte AlphaBackgroundDisabled = 77;
			/// <summary>Alpha for disabled input border.</summary>
			public const byte AlphaBorderDisabled = 80;
			/// <summary>Alpha for pointer-over input background.</summary>
			public const byte AlphaBackgroundHover = 20;
			/// <summary>Alpha for normal input border.</summary>
			public const byte AlphaBorderNormal = 55;
			/// <summary>Alpha for pointer-over input border.</summary>
			public const byte AlphaBorderHover = 80;
		}
		// ── NativeAccentColor ─────────────────────────────────────────────────────────
		/// <summary>
		/// Alpha values specific to the NativeAccentColorService override dictionary.
		/// </summary>
		public static class NativeAccentColor
		{
			/// <summary>Alpha for AccentFillColorTertiaryBrush in the native accent override.</summary>
			public const byte AlphaFillTertiary = 204;
			/// <summary>Alpha for TextOnAccentFillColorSecondaryBrush in the native accent override.</summary>
			public const byte AlphaTextOnAccentSecondary = 178;
		}
	}
}
