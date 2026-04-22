namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Represents the application's theme mode preference.
	/// Maps to WinUI's ElementTheme but provides a cleaner abstraction
	/// with explicit "follow system" semantics.
	/// </summary>
	public enum ThemeMode
	{
		/// <summary>
		/// Follow the Windows system theme setting.
		/// Unlike ElementTheme.Default (which defaults to Dark),
		/// this mode actively detects and tracks the system theme.
		/// </summary>
		System = 0,
		/// <summary>
		/// Force light theme regardless of system setting.
		/// </summary>
		Light = 1,
		/// <summary>
		/// Force dark theme regardless of system setting.
		/// </summary>
		Dark = 2,
		/// <summary>
		/// Uses color theory to derive a full palette from a user-chosen background color.
		/// Accent color, text colors, and surface hierarchy are calculated automatically.
		/// Backdrop effects are disabled in this mode.
		/// </summary>
		TheoryTheme = 3,

		// Step 1 Add
		/// <summary>
		/// Provides native or custom image-based backdrop effects.
		/// Native mode offers Mica, Mica Alt, and Acrylic.
		/// Custom mode processes a user-chosen image into a Mica-like blurred backdrop.
		/// Light/dark polarity follows the system theme.
		/// </summary>
        Backdrop = 4
	}
}
