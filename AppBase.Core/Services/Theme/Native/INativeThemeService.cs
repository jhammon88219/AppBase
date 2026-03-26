using Microsoft.UI.Xaml;
using System;

namespace AppBase.Core.Services.Theme.Native
{
	/// <summary>
	/// Provides window-level theme management.
	/// Handles Light/Dark/System theme switching, caption button theming,
	/// and forces {ThemeResource} re-evaluation after runtime resource changes.
	/// </summary>
	public interface INativeThemeService
	{
		/// <summary>
		/// Initializes the service with the window and root element to manage.
		/// Must be called after the window content is loaded.
		/// </summary>
		/// <param name="window">The window whose title bar caption buttons this service manages.</param>
		/// <param name="rootElement">The root FrameworkElement to apply theme to (typically the root Grid).</param>
		void Initialize(Window window, FrameworkElement rootElement);
		/// <summary>
		/// Gets whether the service has been initialized.
		/// </summary>
		bool IsInitialized { get; }
		/// <summary>
		/// Gets or sets the current theme mode preference.
		/// Changes are applied immediately and persisted to settings.
		/// </summary>
		ThemeMode ThemeMode { get; set; }
		/// <summary>
		/// Gets the actual theme currently being applied (Light or Dark).
		/// When ThemeMode is System, this reflects the detected Windows theme.
		/// </summary>
		ElementTheme ActualTheme { get; }
		/// <summary>
		/// Forces all {ThemeResource} bindings on the root element to re-evaluate
		/// by briefly toggling RequestedTheme then restoring it.
		/// Call this after runtime ResourceDictionary changes (e.g., custom accent color injection).
		/// </summary>
		void ForceThemeRefresh();
		/// <summary>
		/// Fired when the actual applied theme changes.
		/// Occurs when ThemeMode changes, or when ThemeMode is System and the Windows theme changes.
		/// </summary>
		event EventHandler<ElementTheme>? ActualThemeChanged;
	}
}