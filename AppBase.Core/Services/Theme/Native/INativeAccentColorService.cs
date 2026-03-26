using Microsoft.UI.Xaml;
using Windows.UI;

namespace AppBase.Core.Services.Theme.Native
{
	/// <summary>
	/// Provides custom accent color management for WinUI 3 controls.
	/// Injects ResourceDictionary overrides to apply a user-chosen accent color
	/// in place of the Windows system accent color.
	/// </summary>
	public interface INativeAccentColorService
	{
		/// <summary>
		/// Initializes the service with the root element needed for ForceThemeRefresh.
		/// Must be called after the window content is loaded.
		/// </summary>
		/// <param name="rootElement">The root FrameworkElement (typically the root Grid).</param>
		void Initialize(FrameworkElement rootElement);
		/// <summary>
		/// Gets whether the service has been initialized with a root element.
		/// </summary>
		bool IsInitialized { get; }
		/// <summary>
		/// Gets or sets whether to use the Windows system accent color.
		/// When true, no custom overrides are applied and controls follow system settings.
		/// When false, CustomAccentColor is applied to all WinUI 3 controls.
		/// </summary>
		bool UseSystemAccentColor { get; set; }
		/// <summary>
		/// Gets or sets the custom accent color.
		/// Only applied when UseSystemAccentColor is false.
		/// Changes are persisted to settings and applied immediately.
		/// </summary>
		Color CustomAccentColor { get; set; }
		/// <summary>
		/// Applies or removes the accent color override based on current settings.
		/// Call once at startup (before UI loads) to pre-inject the ResourceDictionary.
		/// Runtime changes to UseSystemAccentColor and CustomAccentColor call this automatically.
		/// </summary>
		void ApplyAccentColor();
	}
}
