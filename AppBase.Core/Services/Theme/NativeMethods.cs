using System;
using System.Runtime.InteropServices;

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Native Windows API methods for theme-related functionality.
	/// </summary>
	internal static class NativeMethods
	{
		/// <summary>
		/// Sets the title bar to use dark mode appearance.
		/// </summary>
		public const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

		/// <summary>
		/// Sets the value of Desktop Window Manager (DWM) non-client rendering attributes for a window.
		/// </summary>
		/// <param name="hwnd">The handle to the window.</param>
		/// <param name="attr">The attribute to set.</param>
		/// <param name="attrValue">The attribute value.</param>
		/// <param name="attrSize">The size of the attribute value in bytes.</param>
		/// <returns>0 (S_OK) if successful, otherwise an error code.</returns>
		[DllImport("dwmapi.dll")]
		public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
	}
}
