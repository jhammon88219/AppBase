using AppBase.Core.Services.Theme.Native;
using AppBase.Core.Services.Theme.Theory;
using AppBase.Core.Services.Windowing;
using AppBase.Shell;
using Microsoft.Extensions.Logging;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;

namespace AppBase.Services.Windowing
{
	public class WindowManagerService : IWindowManagerService
	{
		private readonly ILogger<WindowManagerService> _logger;
		private readonly ITheoryThemeService _theoryThemeService;
		private readonly INativeThemeService _nativeThemeService;
		private readonly AppBase.Services.Navigation.INavigationService _navigationService;
		private readonly IServiceProvider _serviceProvider;
		private readonly List<SecondaryWindow> _openWindows = new();

		public WindowManagerService(
			ILogger<WindowManagerService> logger, 
			ITheoryThemeService theoryThemeService,
			INativeThemeService nativeThemeService,
			AppBase.Services.Navigation.INavigationService navigationService,
			IServiceProvider serviceProvider)
		{
			_logger = logger;
			_theoryThemeService = theoryThemeService;
			_nativeThemeService = nativeThemeService;
			_navigationService = navigationService;
			_serviceProvider = serviceProvider;

			// Subscribe to theme change events so we can sync all secondary windows
			_theoryThemeService.ThemeChanged += OnThemeChanged;
			_nativeThemeService.ActualThemeChanged += OnActualThemeChanged;
		}

		public Window OpenWindow(string pageKey, object? parameter = null, string? title = null)
		{
			_logger.LogInformation("Opening secondary window for {PageKey}", pageKey);

			Type? pageType = _navigationService.GetPageType(pageKey);
			if (pageType == null)
			{
				_logger.LogError("Could not open window: unknown page key {PageKey}", pageKey);
				throw new ArgumentException($"Unknown page key: {pageKey}", nameof(pageKey));
			}

			SecondaryWindow window = new SecondaryWindow();
			
			if (!string.IsNullOrEmpty(title))
			{
				window.SetTitle(title);
			}

			UpdateCaptionButtonTheme(window);
			UpdateWindowBackground(window);
			SyncWindowThemePolarity(window);

			_openWindows.Add(window);
			window.Closed += (s, e) => _openWindows.Remove(window);

			// Resolve page from DI to support parameter constructors (Frame.Navigate fails on these)
			if (_serviceProvider.GetService(pageType) is Page newPage)
			{
				window.RootFrame.Content = newPage;

				if (newPage.DataContext is AppBase.Services.Navigation.INavigationAware aware)
				{
					_ = aware.OnNavigatedToAsync(new AppBase.Services.Navigation.NavigationContext(parameter));
				}
			}
			else
			{
				_logger.LogError("Could not create page from DI: {PageType}", pageType);
			}

			window.Activate();

			return window;
		}

		// ── Theme sync event handlers ────────────────────────────────────────────

		private void OnThemeChanged(object? sender, EventArgs e)
		{
			_logger.LogInformation("ThemeChanged fired — syncing {Count} secondary window(s).", _openWindows.Count);

			foreach (SecondaryWindow window in _openWindows)
			{
				UpdateCaptionButtonTheme(window);
				UpdateWindowBackground(window);
				SyncWindowThemePolarity(window);
			}
		}

		private void OnActualThemeChanged(object? sender, ElementTheme newTheme)
		{
			_logger.LogInformation("ActualThemeChanged fired ({Theme}) — syncing {Count} secondary window(s).", newTheme, _openWindows.Count);

			foreach (SecondaryWindow window in _openWindows)
			{
				UpdateCaptionButtonTheme(window);
				UpdateWindowBackground(window);
				SyncWindowThemePolarity(window);
			}
		}

		// ── Private helpers ──────────────────────────────────────────────────────

		/// <summary>
		/// Sets the secondary window's caption button colors to match the current palette,
		/// or resets them to defaults if no TheoryTheme palette is active.
		/// </summary>
		private void UpdateCaptionButtonTheme(SecondaryWindow window)
		{
			if (!AppWindowTitleBar.IsCustomizationSupported())
				return;

			AppWindowTitleBar titleBar = window.AppWindow.TitleBar;
			titleBar.ButtonBackgroundColor = Colors.Transparent;
			titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;

			if (_theoryThemeService.CurrentPalette != null)
			{
				Windows.UI.Color textPrimary = _theoryThemeService.CurrentPalette.TextPrimary;
				Windows.UI.Color surfaceAlt = _theoryThemeService.CurrentPalette.SurfaceAlt;
				
				titleBar.ButtonForegroundColor = textPrimary;
				titleBar.ButtonInactiveForegroundColor = _theoryThemeService.CurrentPalette.TextSecondary;
				titleBar.ButtonHoverBackgroundColor = surfaceAlt;
				titleBar.ButtonHoverForegroundColor = textPrimary;
				titleBar.ButtonPressedBackgroundColor = _theoryThemeService.CurrentPalette.Accent;
				titleBar.ButtonPressedForegroundColor = _theoryThemeService.CurrentPalette.TextOnAccent;
			}
			else
			{
				titleBar.ButtonForegroundColor = null;
				titleBar.ButtonInactiveForegroundColor = null;
				titleBar.ButtonHoverBackgroundColor = null;
				titleBar.ButtonHoverForegroundColor = null;
				titleBar.ButtonPressedBackgroundColor = null;
				titleBar.ButtonPressedForegroundColor = null;
			}
		}

		/// <summary>
		/// Sets the secondary window's root background to match the TheoryTheme palette,
		/// or clears it so WinUI's default {ThemeResource} takes over.
		/// </summary>
		private void UpdateWindowBackground(SecondaryWindow window)
		{
			if (_theoryThemeService.CurrentPalette != null)
			{
				window.RootPanel.Background = new SolidColorBrush(_theoryThemeService.CurrentPalette.Background);
			}
			else
			{
				window.RootPanel.Background = null;
			}
		}

		/// <summary>
		/// Syncs the secondary window's RequestedTheme polarity with the main window
		/// and forces {ThemeResource} rebinding so controls pick up the new palette.
		/// </summary>
		private void SyncWindowThemePolarity(SecondaryWindow window)
		{
			ElementTheme desiredTheme;

			if (_theoryThemeService.CurrentPalette != null)
			{
				desiredTheme = _theoryThemeService.CurrentPalette.IsDark
					? ElementTheme.Dark
					: ElementTheme.Light;
			}
			else
			{
				desiredTheme = _nativeThemeService.ActualTheme switch
				{
					ElementTheme.Dark => ElementTheme.Dark,
					ElementTheme.Light => ElementTheme.Light,
					_ => ElementTheme.Default
				};
			}

			window.ForceThemeRefresh(desiredTheme);
		}
	}
}
