using AppBase.Services.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.UI;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Provides window-level theme and backdrop management.
	/// Uses FrameworkElement.ActualThemeChanged for reliable system theme detection,
	/// ElementTheme on root FrameworkElement for runtime switching,
	/// and AppWindowTitleBar.PreferredTheme for caption button theming.
	/// </summary>
	public class NativeThemeService : INativeThemeService
	{
		// Fields
		private readonly ILogger<NativeThemeService> _logger;
		private readonly ISettingsService _settingsService;

		// UI references (set during Initialize)
		private Window? _window;
		private FrameworkElement? _rootElement;

		// Cached state
		private ElementTheme _actualTheme = ElementTheme.Default;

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
		public BackdropMode BackdropMode
		{
			get => _settingsService.Settings.BackdropMode;
			set
			{
				if (_settingsService.Settings.BackdropMode == value)
				{
					return;
				}

				_settingsService.Settings.BackdropMode = value;
				_logger.LogInformation("BackdropMode changed to {BackdropMode}", value);

				ApplyBackdrop();
			}
		}
		public ElementTheme ActualTheme => _actualTheme;
		public bool IsMicaSupported => MicaController.IsSupported();
		public bool IsAcrylicSupported => DesktopAcrylicController.IsSupported();

		// Constructor
		public NativeThemeService(ILogger<NativeThemeService> logger, ISettingsService settingsService)
		{
			_logger = logger;
			_settingsService = settingsService;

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

			// Hook ActualThemeChanged — fires on UI thread for BOTH system theme
			// changes and programmatic RequestedTheme changes.
			_rootElement.ActualThemeChanged += OnActualThemeChanged;

			// Set initial transparent caption button backgrounds for backdrop effects
			if (AppWindowTitleBar.IsCustomizationSupported())
			{
				_window.AppWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
				_window.AppWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
			}

			// Apply saved preferences
			ApplyTheme();
			ApplyBackdrop();

			_logger.LogInformation(
				"NativeThemeService initialized. Mica supported: {MicaSupported}, Acrylic supported: {AcrylicSupported}",
				IsMicaSupported, IsAcrylicSupported);
		}
		//
		public void ForceThemeRefresh()
		{
			if (_rootElement == null)
			{
				_logger.LogWarning("ForceThemeRefresh called before Initialize.");
				return;
			}

			ElementTheme currentActual = _rootElement.ActualTheme;

			// Step 1: Toggle to the opposite theme to invalidate all {ThemeResource} binding caches
			_rootElement.RequestedTheme = currentActual == ElementTheme.Dark
				? ElementTheme.Light
				: ElementTheme.Dark;

			// Step 2: Restore to the correct requested theme based on the ThemeMode setting
			// Toggling against ActualTheme (not RequestedTheme) ensures this works
			// even when RequestedTheme is ElementTheme.Default (System mode).
			_rootElement.RequestedTheme = ThemeMode switch
			{
				ThemeMode.Light => ElementTheme.Light,
				ThemeMode.Dark => ElementTheme.Dark,
				ThemeMode.System => ElementTheme.Default,
				_ => ElementTheme.Default
			};

			_logger.LogDebug("ForceThemeRefresh completed. Restored to {ThemeMode}", ThemeMode);
		}

		// Private Methods — Theme
		/// <summary>
		/// Applies the current theme mode to the root element.
		/// Setting ElementTheme.Default tells WinUI to follow the system theme natively,
		/// which triggers ActualThemeChanged when the OS theme changes.
		/// </summary>
		private void ApplyTheme()
		{
			if (_rootElement == null)
			{
				_logger.LogWarning("ApplyTheme called before Initialize.");
				return;
			}

			ElementTheme themeToApply = ThemeMode switch
			{
				ThemeMode.Light => ElementTheme.Light,
				ThemeMode.Dark => ElementTheme.Dark,
				ThemeMode.System => ElementTheme.Default,
				_ => ElementTheme.Default
			};

			_rootElement.RequestedTheme = themeToApply;

			_logger.LogInformation("ApplyTheme set RequestedTheme to {Theme}", themeToApply);
		}
		/// <summary>
		/// Handles all theme-dependent updates when the actual resolved theme changes.
		/// Fires for both system theme changes (when in System mode) and programmatic switches.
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
				UpdateRootElementBackground(newTheme);

				ActualThemeChanged?.Invoke(this, newTheme);
			}
		}
		/// <summary>
		/// Updates caption button foreground/background to match the current theme.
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
		// Private Methods — Backdrop
		/// <summary>
		/// Applies the current backdrop mode to the window.
		/// Handles platform capability detection and graceful fallback.
		/// </summary>
		private void ApplyBackdrop()
		{
			if (_window == null)
			{
				_logger.LogWarning("ApplyBackdrop called before Initialize.");
				return;
			}

			SystemBackdrop? backdrop = BackdropMode switch
			{
				BackdropMode.Mica => IsMicaSupported ? new MicaBackdrop() : null,
				BackdropMode.MicaAlt => IsMicaSupported ? new MicaBackdrop { Kind = MicaKind.BaseAlt } : null,
				BackdropMode.Acrylic => IsAcrylicSupported ? new DesktopAcrylicBackdrop() : null,
				BackdropMode.None => null,
				_ => null
			};

			_window.SystemBackdrop = backdrop;

			ElementTheme currentTheme = _rootElement?.ActualTheme ?? ElementTheme.Default;
			UpdateRootElementBackground(currentTheme);

			if (backdrop == null && BackdropMode != BackdropMode.None)
			{
				_logger.LogWarning(
					"Backdrop {BackdropMode} not supported on this system. Falling back to solid color.",
					BackdropMode);
			}
			else
			{
				_logger.LogInformation("Backdrop applied: {BackdropMode}", BackdropMode);
			}
		}
		/// <summary>
		/// Manages root element background for the microsoft-ui-xaml#8249 workaround.
		/// When a backdrop effect is active, background must be null for transparency.
		/// When no backdrop is active, an explicit background is required for theme switching.
		/// </summary>
		private void UpdateRootElementBackground(ElementTheme theme)
		{
			if (_rootElement is not Panel rootPanel)
			{
				_logger.LogWarning("Root element is not a Panel, cannot set background.");
				return;
			}

			bool hasActiveBackdrop = BackdropMode switch
			{
				BackdropMode.Mica => IsMicaSupported,
				BackdropMode.MicaAlt => IsMicaSupported,
				BackdropMode.Acrylic => IsAcrylicSupported,
				BackdropMode.None => false,
				_ => false
			};

			if (hasActiveBackdrop)
			{
				rootPanel.Background = null;
			}
			else
			{
				Color backgroundColor = theme == ElementTheme.Light ? Color.FromArgb(255, 243, 243, 243) : Color.FromArgb(255, 32, 32, 32);

				rootPanel.Background = new SolidColorBrush(backgroundColor);
			}

			_logger.LogDebug("Root background updated. HasActiveBackdrop: {HasActiveBackdrop}, Theme: {Theme}",hasActiveBackdrop, theme);
		}
	}
}