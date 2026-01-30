namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Specifies the window backdrop material type.
	/// </summary>
	public enum BackdropType
	{
		/// <summary>
		/// No backdrop effect. Uses solid color background.
		/// </summary>
		None,

		/// <summary>
		/// Standard Mica material. Recommended for most windows.
		/// </summary>
		Mica,

		/// <summary>
		/// Mica Alt variant. Tinted differently, suited for tabbed title bars.
		/// </summary>
		MicaAlt,

		/// <summary>
		/// Desktop Acrylic. Blurs content behind the window.
		/// </summary>
		Acrylic
	}
}
