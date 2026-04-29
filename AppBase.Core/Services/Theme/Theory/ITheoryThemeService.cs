using Microsoft.UI.Xaml;
using System;

namespace AppBase.Core.Services.Theme.Theory
{
	/// <summary>
	/// Provides TheoryTheme management — derives a full color palette from a user-chosen
	/// background color and injects it into WinUI 3 resources as brush overrides.
	/// </summary>
	public interface ITheoryThemeService
	{
		/// <summary>
		/// Fired after Apply() or Remove() completes, signaling that the active
		/// palette (or lack thereof) has changed.  Subscribers such as
		/// WindowManagerService use this to re-theme secondary windows.
		/// </summary>
		event EventHandler? ThemeChanged;
		/// <summary>
		/// Initializes the service with the root element needed for theme refresh.
		/// Must be called after the window content is loaded.
		/// </summary>
		/// <param name="rootElement">The root FrameworkElement (typically the root Grid).</param>
		void Initialize(FrameworkElement rootElement);
		/// <summary>
		/// Gets whether the service has been initialized with a root element.
		/// </summary>
		bool IsInitialized { get; }
		/// <summary>
		/// Gets the most recently derived palette.
		/// Null until Apply() has been called at least once.
		/// </summary>
		TheoryColorPalette? CurrentPalette { get; }
		/// <summary>
		/// Derives a fresh palette from current settings and injects it into
		/// Application.Current.Resources as brush overrides.
		/// Called by NativeThemeService when ThemeMode is TheoryTheme.
		/// </summary>
		void Apply();
		/// <summary>
		/// Removes the injected resource overrides and clears CurrentPalette.
		/// Called by NativeThemeService when switching away from TheoryTheme.
		/// </summary>
		void Remove();
	}
}
