namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Represents the window backdrop effect preference.
	/// Maps to WinUI's SystemBackdrop types with platform-aware fallback support.
	/// </summary>
	public enum BackdropMode
	{
		/// <summary>
		/// No backdrop effect - uses solid window background color.
		/// Works on all Windows versions.
		/// </summary>
		None = 0,

		/// <summary>
		/// Mica effect - subtle tinting based on desktop wallpaper.
		/// Requires Windows 11 Build 22000+. Falls back to None on Windows 10.
		/// </summary>
		Mica = 1,

		/// <summary>
		/// Mica Alt effect - stronger tinting variant of Mica.
		/// Requires Windows 11 Build 22000+. Falls back to None on Windows 10.
		/// </summary>
		MicaAlt = 2,

		/// <summary>
		/// Desktop Acrylic effect - blurred transparency showing desktop content.
		/// Requires Windows 10 Build 17763+. May degrade when window is inactive,
		/// battery saver is active, or transparency effects are disabled.
		/// </summary>
		Acrylic = 3
	}
}
