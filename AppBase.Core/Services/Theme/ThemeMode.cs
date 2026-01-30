namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Specifies the application's theme mode preference.
	/// </summary>
	public enum ThemeMode
	{
		/// <summary>
		/// Follow the system's current theme setting.
		/// </summary>
		System,

		/// <summary>
		/// Use light theme regardless of system setting.
		/// </summary>
		Light,

		/// <summary>
		/// Use dark theme regardless of system setting.
		/// </summary>
		Dark
	}
}
