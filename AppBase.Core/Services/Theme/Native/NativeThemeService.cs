using AppBase.Core.Services.Theme.Theory;
using AppBase.Services.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using System;

namespace AppBase.Core.Services.Theme.Native
{
	/// <summary>
	/// Provides window-level theme management.
	/// Uses FrameworkElement.ActualThemeChanged for reliable system theme detection,
	/// ElementTheme on the root FrameworkElement for runtime switching,
	/// and AppWindowTitleBar.PreferredTheme for caption button theming.
	/// </summary>
	public class NativeThemeService : INativeThemeService
	{
		// Fields
		private readonly ILogger<NativeThemeService> _logger;
		private readonly ISettingsService _settingsService;
		private Window? _window;
		private FrameworkElement? _rootElement;
		private ElementTheme _actualTheme = ElementTheme.Default;
		private bool _isRefreshPending;
		private readonly ITheoryThemeService _theoryThemeService;

		// Public Properties
		public bool IsInitialized => _window != null && _rootElement != null;
		public ThemeMode ThemeMode
		{
			get => _settingsService.Settings.ThemeMode;
			set
			{
				if (_settingsService.Settings.ThemeMode == value)
				{
					return;
				}

				_settingsService.Settings.ThemeMode = value;
				_logger.LogInformation("ThemeMode changed to {ThemeMode}", value);

				ApplyTheme();
			}
		}
		public ElementTheme ActualTheme => _actualTheme;

		// Constructor
		public NativeThemeService(ILogger<NativeThemeService> logger,
			                      ISettingsService settingsService,
								  ITheoryThemeService theoryThemeService)
		{
			_logger = logger;
			_settingsService = settingsService;
			_theoryThemeService = theoryThemeService;

			_logger.LogInformation("NativeThemeService constructed.");
		}

		// Events
		public event EventHandler<ElementTheme>? ActualThemeChanged;

		// Public Methods
		public void Initialize(Window window, FrameworkElement rootElement)
		{
			if (window == null)
			{
				_logger.LogError("Initialize called with null window.");
				throw new ArgumentNullException(nameof(window));
			}

			if (rootElement == null)
			{
				_logger.LogError("Initialize called with null rootElement.");
				throw new ArgumentNullException(nameof(rootElement));
			}

			_window = window;
			_rootElement = rootElement;

			_rootElement.ActualThemeChanged += OnActualThemeChanged;

			if (AppWindowTitleBar.IsCustomizationSupported())
			{
				_window.AppWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
				_window.AppWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
			}

			ApplyTheme();

			_logger.LogInformation("NativeThemeService initialized.");
		}


		// Step 2 Replace
		public void ForceThemeRefreshOLD()
		{
			if (_rootElement == null)
			{
				_logger.LogWarning("ForceThemeRefresh called before Initialize.");
				return;
			}

			if (_isRefreshPending)
			{
				_logger.LogDebug("ForceThemeRefresh already pending, coalescing.");
				return;
			}

			_isRefreshPending = true;

			_rootElement.DispatcherQueue.TryEnqueue(() =>
			{
				_isRefreshPending = false;

				if (_rootElement == null)
				{
					return;
				}

				ElementTheme themeToRestore = ThemeMode switch
				{
					ThemeMode.Light => ElementTheme.Light,
					ThemeMode.Dark => ElementTheme.Dark,
					ThemeMode.TheoryTheme => _theoryThemeService.CurrentPalette?.IsDark == true
						? ElementTheme.Dark
						: ElementTheme.Light,
					ThemeMode.System => ElementTheme.Default,
					_ => ElementTheme.Default
				};

				ElementTheme toggleTarget;

				if (themeToRestore == ElementTheme.Light)
				{
					toggleTarget = ElementTheme.Dark;
				}
				else if (themeToRestore == ElementTheme.Dark)
				{
					toggleTarget = ElementTheme.Light;
				}
				else
				{
					toggleTarget = _rootElement.ActualTheme == ElementTheme.Dark
						? ElementTheme.Light
						: ElementTheme.Dark;
				}

				_rootElement.RequestedTheme = toggleTarget;
				_rootElement.RequestedTheme = themeToRestore;

				_logger.LogDebug("ForceThemeRefresh completed. Restored to {ThemeMode}", ThemeMode);
			});
		}
		// With
		public void ForceThemeRefresh()
		{
			if (_rootElement == null)
			{
				_logger.LogWarning("ForceThemeRefresh called before Initialize.");
				return;
			}

			if (_isRefreshPending)
			{
				_logger.LogDebug("ForceThemeRefresh already pending, coalescing.");
				return;
			}

			_isRefreshPending = true;

			_rootElement.DispatcherQueue.TryEnqueue(() =>
			{
				_isRefreshPending = false;

				if (_rootElement == null)
				{
					return;
				}

				ElementTheme themeToRestore = ThemeMode switch
				{
					ThemeMode.Light => ElementTheme.Light,
					ThemeMode.Dark => ElementTheme.Dark,
					ThemeMode.TheoryTheme => _theoryThemeService.CurrentPalette?.IsDark == true
						? ElementTheme.Dark
						: ElementTheme.Light,
					ThemeMode.System => ElementTheme.Default,
					// Added: Backdrop follows system polarity
					ThemeMode.Backdrop => ElementTheme.Default,
					_ => ElementTheme.Default
				};

				ElementTheme toggleTarget;

				if (themeToRestore == ElementTheme.Light)
				{
					toggleTarget = ElementTheme.Dark;
				}
				else if (themeToRestore == ElementTheme.Dark)
				{
					toggleTarget = ElementTheme.Light;
				}
				else
				{
					toggleTarget = _rootElement.ActualTheme == ElementTheme.Dark
						? ElementTheme.Light
						: ElementTheme.Dark;
				}

				_rootElement.RequestedTheme = toggleTarget;
				_rootElement.RequestedTheme = themeToRestore;

				_logger.LogDebug("ForceThemeRefresh completed. Restored to {ThemeMode}", ThemeMode);
			});
		}

		// Step 3 Replace
		private void ApplyThemeOLD()
		{
			if (_rootElement == null)
			{
				_logger.LogWarning("ApplyTheme called before Initialize.");
				return;
			}

			if (ThemeMode == ThemeMode.TheoryTheme)
			{
				_theoryThemeService.Apply();

				ElementTheme derivedTheme = _theoryThemeService.CurrentPalette?.IsDark == true
					? ElementTheme.Dark
					: ElementTheme.Light;

				_rootElement.RequestedTheme = derivedTheme;
				ForceThemeRefresh();

				_logger.LogInformation("TheoryTheme applied. Derived polarity: {Theme}", derivedTheme);
				return;
			}

			if (_theoryThemeService.CurrentPalette != null)
			{
				_theoryThemeService.Remove();
			}

			ElementTheme themeToApply = ThemeMode switch
			{
				ThemeMode.Light => ElementTheme.Light,
				ThemeMode.Dark => ElementTheme.Dark,
				ThemeMode.System => ElementTheme.Default,
				_ => ElementTheme.Default
			};

			_rootElement.RequestedTheme = themeToApply;
			
			ForceThemeRefresh();

			_logger.LogInformation("ApplyTheme set RequestedTheme to {Theme}", themeToApply);
		}
		// With
		private void ApplyTheme()
		{
			if (_rootElement == null)
			{
				_logger.LogWarning("ApplyTheme called before Initialize.");
				return;
			}

			if (ThemeMode == ThemeMode.TheoryTheme)
			{
				_theoryThemeService.Apply();

				ElementTheme derivedTheme = _theoryThemeService.CurrentPalette?.IsDark == true
					? ElementTheme.Dark
					: ElementTheme.Light;

				_rootElement.RequestedTheme = derivedTheme;
				ForceThemeRefresh();

				_logger.LogInformation("TheoryTheme applied. Derived polarity: {Theme}", derivedTheme);
				return;
			}

			if (_theoryThemeService.CurrentPalette != null)
			{
				_theoryThemeService.Remove();
			}

			ElementTheme themeToApply = ThemeMode switch
			{
				ThemeMode.Light => ElementTheme.Light,
				ThemeMode.Dark => ElementTheme.Dark,
				ThemeMode.System => ElementTheme.Default,
				// Added: Backdrop follows system polarity
				ThemeMode.Backdrop => ElementTheme.Default,
				_ => ElementTheme.Default
			};

			_rootElement.RequestedTheme = themeToApply;

			ForceThemeRefresh();

			_logger.LogInformation("ApplyTheme set RequestedTheme to {Theme}", themeToApply);
		}



		//Private Helpers
		/// <summary>
		/// Updates caption buttons and fires ActualThemeChanged when the resolved theme changes.
		/// NativeBackdropService listens to ActualThemeChanged to update root background.
		/// Already on the UI thread — no DispatcherQueue marshaling needed.
		/// </summary>
		private void OnActualThemeChanged(FrameworkElement sender, object args)
		{
			ElementTheme newTheme = sender.ActualTheme;

			_logger.LogInformation("ActualThemeChanged fired. New theme: {Theme}", newTheme);

			if (_actualTheme != newTheme)
			{
				_actualTheme = newTheme;

				UpdateCaptionButtonTheme(newTheme);

				ActualThemeChanged?.Invoke(this, newTheme);
			}
		}
		/// <summary>
		/// Updates caption button foreground to match the current theme.
		/// Uses AppWindowTitleBar.PreferredTheme (SDK 1.7+).
		/// </summary>
		private void UpdateCaptionButtonTheme(ElementTheme theme)
		{
			if (_window == null || !AppWindowTitleBar.IsCustomizationSupported())
			{
				return;
			}

			AppWindowTitleBar titleBar = _window.AppWindow.TitleBar;

			titleBar.PreferredTheme = theme switch
			{
				ElementTheme.Dark => TitleBarTheme.Dark,
				ElementTheme.Light => TitleBarTheme.Light,
				_ => TitleBarTheme.UseDefaultAppMode
			};

			titleBar.ButtonBackgroundColor = Colors.Transparent;
			titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;

			_logger.LogInformation("Caption button theme updated to match {Theme}", theme);
		}
	}
}