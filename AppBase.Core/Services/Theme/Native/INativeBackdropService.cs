using Microsoft.UI.Xaml;

namespace AppBase.Core.Services.Theme.Native
{
	/// <summary>
	/// Provides window backdrop effect management.
	/// Handles Mica, Acrylic, and fallback solid color backgrounds.
	/// </summary>
	public interface INativeBackdropService
	{
		/// <summary>
		/// Initializes the service with the window and root element to manage.
		/// Must be called after the window content is loaded, and after INativeThemeService is initialized.
		/// </summary>
		/// <param name="window">The window to apply backdrop effects to.</param>
		/// <param name="rootElement">The root FrameworkElement whose background this service manages.</param>
		void Initialize(Window window, FrameworkElement rootElement);
		/// <summary>
		/// Gets whether the service has been initialized.
		/// </summary>
		bool IsInitialized { get; }
		/// <summary>
		/// Gets or sets the current backdrop effect preference.
		/// Changes are applied immediately and persisted to settings.
		/// Unsupported modes fall back gracefully based on platform capabilities.
		/// </summary>
		BackdropMode BackdropMode { get; set; }
		/// <summary>
		/// Gets whether Mica backdrop effects are supported on this system.
		/// Requires Windows 11 Build 22000 or later.
		/// </summary>
		bool IsMicaSupported { get; }
		/// <summary>
		/// Gets whether Desktop Acrylic backdrop effects are supported on this system.
		/// Requires Windows 10 Build 17763 or later.
		/// </summary>
		bool IsAcrylicSupported { get; }
		/// <summary>
		/// Reapplies the current backdrop and root background.
		/// Call after TheoryTheme is removed to restore correct backdrop state.
		/// </summary>
		void Reapply();
	}
}
