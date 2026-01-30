using Microsoft.UI.Xaml;
using System;
using Windows.UI;

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Provides complete control over the application's visual appearance including
	/// theme mode, backdrop effects, accent colors, and system theme synchronization.
	/// </summary>
	public interface IThemeService
	{
		/// <summary>
		/// Initializes the theme service with the application window.
		/// Must be called after the window is activated.
		/// </summary>
		/// <param name="window">The application's main window.</param>
		void Initialize(Window window);

		/// <summary>
		/// Gets whether the service has been initialized.
		/// </summary>
		bool IsInitialized { get; }

		/// <summary>
		/// Gets or sets the user's theme preference.
		/// </summary>
		ThemeMode CurrentTheme { get; set; }

		/// <summary>
		/// Gets the actual theme being displayed (Light or Dark).
		/// When CurrentTheme is System, this reflects the resolved system theme.
		/// </summary>
		ElementTheme ActualTheme { get; }

		/// <summary>
		/// Gets whether the current actual theme is dark.
		/// </summary>
		bool IsDarkTheme { get; }

		/// <summary>
		/// Gets or sets the window backdrop type.
		/// </summary>
		BackdropType CurrentBackdrop { get; set; }

		/// <summary>
		/// Gets whether High Contrast mode is currently active.
		/// </summary>
		bool IsHighContrastActive { get; }

		/// <summary>
		/// Gets or sets whether the app uses a custom accent color or follows the system.
		/// </summary>
		bool UseCustomAccentColor { get; set; }

		/// <summary>
		/// Gets or sets the custom accent color. Only applied when UseCustomAccentColor is true.
		/// </summary>
		Color CustomAccentColor { get; set; }

		/// <summary>
		/// Gets the currently active accent color (either system or custom).
		/// </summary>
		Color ActiveAccentColor { get; }

		/// <summary>
		/// Raised when the actual displayed theme changes.
		/// </summary>
		event EventHandler<ElementTheme>? ThemeChanged;

		/// <summary>
		/// Raised when High Contrast mode is enabled or disabled.
		/// </summary>
		event EventHandler<bool>? HighContrastChanged;

		/// <summary>
		/// Raised when the active accent color changes.
		/// </summary>
		event EventHandler<Color>? AccentColorChanged;
	}
}
