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
		Dark = 2
	}
}
