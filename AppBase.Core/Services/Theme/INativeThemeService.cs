//using Microsoft.UI.Xaml;
//using System;
//using Windows.UI;

//namespace AppBase.Core.Services.Theme
//{
//	/// <summary>
//	/// Provides window-level theme, backdrop, and accent color management.
//	/// Handles runtime theme switching, system theme detection, and backdrop effects.
//	/// </summary>
//	public interface INativeThemeService
//	{
//		/// <summary>
//		/// Initializes the service with the window and root element to manage.
//		/// Must be called after the window content is loaded.
//		/// </summary>
//		/// <param name="window">The window to apply backdrop effects to.</param>
//		/// <param name="rootElement">The root FrameworkElement to apply theme to (typically the root Grid).</param>
//		void Initialize(Window window, FrameworkElement rootElement);

//		/// <summary>
//		/// Gets whether the service has been initialized with a window and root element.
//		/// </summary>
//		bool IsInitialized { get; }

//		/// <summary>
//		/// Gets or sets the current theme mode preference.
//		/// Changes are applied immediately and persisted to settings.
//		/// </summary>
//		ThemeMode ThemeMode { get; set; }

//		/// <summary>
//		/// Gets or sets the current backdrop effect preference.
//		/// Changes are applied immediately and persisted to settings.
//		/// Unsupported backdrop modes fall back gracefully based on platform capabilities.
//		/// </summary>
//		BackdropMode BackdropMode { get; set; }

//		/// <summary>
//		/// Gets or sets whether to use the Windows system accent color.
//		/// When true, accent-colored controls follow the user's Windows personalization settings.
//		/// When false, the custom accent color is used (not yet implemented).
//		/// </summary>
//		bool UseSystemAccentColor { get; set; }

//		/// <summary>
//		/// Gets the actual theme currently being applied (Light or Dark).
//		/// When ThemeMode is System, this reflects the detected Windows theme.
//		/// Useful for components that need to know the resolved theme.
//		/// </summary>
//		ElementTheme ActualTheme { get; }

//		/// <summary>
//		/// Gets whether Mica backdrop effects are supported on this system.
//		/// Requires Windows 11 Build 22000 or later.
//		/// </summary>
//		bool IsMicaSupported { get; }

//		/// <summary>
//		/// Gets whether Desktop Acrylic backdrop effects are supported on this system.
//		/// Requires Windows 10 Build 17763 or later.
//		/// </summary>
//		bool IsAcrylicSupported { get; }

//		/// <summary>
//		/// Fired when the actual applied theme changes.
//		/// This can occur when ThemeMode changes, or when ThemeMode is System
//		/// and the Windows theme changes.
//		/// </summary>
//		event EventHandler<ElementTheme>? ActualThemeChanged;

//		Color CustomAccentColor { get; set; }
//	}
//}

using Microsoft.UI.Xaml;
using System;

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Provides window-level theme and backdrop management.
	/// Handles runtime theme switching, system theme detection, and backdrop effects.
	/// </summary>
	public interface INativeThemeService
	{
		/// <summary>
		/// Initializes the service with the window and root element to manage.
		/// Must be called after the window content is loaded.
		/// </summary>
		/// <param name="window">The window to apply backdrop effects to.</param>
		/// <param name="rootElement">The root FrameworkElement to apply theme to (typically the root Grid).</param>
		void Initialize(Window window, FrameworkElement rootElement);

		/// <summary>
		/// Gets whether the service has been initialized with a window and root element.
		/// </summary>
		bool IsInitialized { get; }

		/// <summary>
		/// Gets or sets the current theme mode preference.
		/// Changes are applied immediately and persisted to settings.
		/// </summary>
		ThemeMode ThemeMode { get; set; }

		/// <summary>
		/// Gets or sets the current backdrop effect preference.
		/// Changes are applied immediately and persisted to settings.
		/// Unsupported backdrop modes fall back gracefully based on platform capabilities.
		/// </summary>
		BackdropMode BackdropMode { get; set; }

		/// <summary>
		/// Gets the actual theme currently being applied (Light or Dark).
		/// When ThemeMode is System, this reflects the detected Windows theme.
		/// Useful for components that need to know the resolved theme.
		/// </summary>
		ElementTheme ActualTheme { get; }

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
		/// Fired when the actual applied theme changes.
		/// This can occur when ThemeMode changes, or when ThemeMode is System
		/// and the Windows theme changes.
		/// </summary>
		event EventHandler<ElementTheme>? ActualThemeChanged;
	}
}