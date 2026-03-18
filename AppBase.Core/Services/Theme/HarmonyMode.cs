
// Step 2. Added this file...

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Represents the accent color harmony strategy used by TheoryTheme.
	/// Determines how the accent color is derived from the user-chosen background color.
	/// </summary>
	public enum HarmonyMode
	{
		/// <summary>
		/// Accent hue sits directly opposite the background on the color wheel (H+180°).
		/// Produces maximum contrast and visual pop. Default mode.
		/// </summary>
		Complementary = 0,

		/// <summary>
		/// Accent hue is offset 150° from the background hue.
		/// Softer than complementary while remaining visually distinct.
		/// </summary>
		SplitComplementary = 1,

		/// <summary>
		/// Accent hue matches the background hue, shifted dramatically in lightness.
		/// Produces a cohesive, intentional appearance.
		/// </summary>
		Monochromatic = 2
	}
}
