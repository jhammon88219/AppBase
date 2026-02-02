using AppBase.Services.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.System;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Provides window-level theme, backdrop, and accent color management.
	/// Uses ElementTheme on root FrameworkElement for runtime switching,
	/// UISettings for system theme detection, and Window.SystemBackdrop for effects.
	/// </summary>
	public class NativeThemeService : INativeThemeService
	{
		// Fields
		private readonly ILogger<NativeThemeService> _logger;
		private readonly ISettingsService _settingsService;

		// UI references (set during Initialize)
		private Window? _window;
		private FrameworkElement? _rootElement;
		private DispatcherQueue? _dispatcherQueue;

		// System theme detection
		private readonly UISettings _uiSettings;

		// Cached state
		private ElementTheme _actualTheme = ElementTheme.Default;

		/// <summary>
		/// Initializes a new instance of NativeThemeService.
		/// </summary>
		/// <param name="logger">Logger for diagnostic output.</param>
		/// <param name="settingsService">Settings service for persistence.</param>
		public NativeThemeService(ILogger<NativeThemeService> logger, ISettingsService settingsService)
		{
			_logger = logger;
			_settingsService = settingsService;

			// Create UISettings for system theme detection
			// This must be created on a UI thread, but the service is created during DI setup
			// which happens on the UI thread in WinUI apps
			_uiSettings = new UISettings();

			_logger.LogInformation("NativeThemeService constructed.");
		}

		// Public Properties
		/// <inheritdoc/>
		public bool IsInitialized => _window != null && _rootElement != null;
		/// <inheritdoc/>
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
		/// <inheritdoc/>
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
		/// <inheritdoc/>
		public bool UseSystemAccentColor
		{
			get => _settingsService.Settings.UseSystemAccentColor;
			set
			{
				if (_settingsService.Settings.UseSystemAccentColor == value)
				{
					return;
				}

				_settingsService.Settings.UseSystemAccentColor = value;
				_logger.LogInformation("UseSystemAccentColor changed to {UseSystemAccentColor}", value);

				// Custom accent color implementation deferred - this is a placeholder for future work
				// When false, we would need to override accent brush resources
			}
		}
		/// <inheritdoc/>
		public ElementTheme ActualTheme => _actualTheme;
		/// <inheritdoc/>
		public bool IsMicaSupported => MicaController.IsSupported();
		/// <inheritdoc/>
		public bool IsAcrylicSupported => DesktopAcrylicController.IsSupported();

		// Events
		/// <inheritdoc/>
		public event EventHandler<ElementTheme>? ActualThemeChanged;

		// Public Methods
		/// <inheritdoc/>
		public void Initialize(Window window, FrameworkElement rootElement)
		{
			// Guard clauses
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

			// Store references
			_window = window;
			_rootElement = rootElement;
			_dispatcherQueue = DispatcherQueue.GetForCurrentThread();

			// Subscribe to system theme changes
			// This event fires on a background thread, so we'll need to dispatch
			_uiSettings.ColorValuesChanged += OnSystemColorValuesChanged;

			// Apply saved settings
			ApplyTheme();
			ApplyBackdrop();

			_logger.LogInformation("NativeThemeService initialized. Mica supported: {MicaSupported}, Acrylic supported: {AcrylicSupported}",
				IsMicaSupported, IsAcrylicSupported);
		}

		// Private Methods
		/// <summary>
		/// Applies the current theme mode to the root element.
		/// Resolves System mode to actual Light/Dark based on Windows settings.
		/// </summary>
		private void ApplyTheme()
		{
			if (_rootElement == null)
			{
				_logger.LogWarning("ApplyTheme called before Initialize.");
				return;
			}

			// Determine the actual theme to apply
			ElementTheme themeToApply = ThemeMode switch
			{
				ThemeMode.Light => ElementTheme.Light,
				ThemeMode.Dark => ElementTheme.Dark,
				ThemeMode.System => DetectSystemTheme(),
				_ => ElementTheme.Default
			};

			// Apply to root element (this is the Microsoft-recommended approach)
			_rootElement.RequestedTheme = themeToApply;

			// Update cached state and fire event if changed
			if (_actualTheme != themeToApply)
			{
				_actualTheme = themeToApply;
				_logger.LogInformation("Actual theme changed to {ActualTheme}", _actualTheme);
				ActualThemeChanged?.Invoke(this, _actualTheme);
			}
		}
		/// <summary>
		/// Detects the current Windows system theme by examining the foreground color.
		/// Uses Microsoft's documented brightness formula.
		/// </summary>
		/// <returns>ElementTheme.Light or ElementTheme.Dark based on system settings.</returns>
		private ElementTheme DetectSystemTheme()
		{
			// Get the system foreground color
			// In dark mode, foreground is light (white-ish)
			// In light mode, foreground is dark (black-ish)
			Color foreground = _uiSettings.GetColorValue(UIColorType.Foreground);

			// Microsoft's documented brightness formula
			// If foreground is light, system is in dark mode
			bool isForegroundLight = ((5 * foreground.G) + (2 * foreground.R) + foreground.B) > (8 * 128);

			return isForegroundLight ? ElementTheme.Dark : ElementTheme.Light;
		}

		// Private Methods - Backdrop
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

			// Determine what backdrop to apply based on preference and platform support
			SystemBackdrop? backdrop = BackdropMode switch
			{
				BackdropMode.Mica => IsMicaSupported ? new MicaBackdrop() : null,
				BackdropMode.MicaAlt => IsMicaSupported ? new MicaBackdrop { Kind = MicaKind.BaseAlt } : null,
				BackdropMode.Acrylic => IsAcrylicSupported ? new DesktopAcrylicBackdrop() : null,
				BackdropMode.None => null,
				_ => null
			};

			// Apply to window - null means solid color fallback
			_window.SystemBackdrop = backdrop;

			// Log if we had to fall back
			if (backdrop == null && BackdropMode != BackdropMode.None)
			{
				_logger.LogWarning("Backdrop {BackdropMode} not supported on this system. Falling back to solid color.",
					BackdropMode);
			}
			else
			{
				_logger.LogInformation("Backdrop applied: {BackdropMode}", BackdropMode);
			}
		}

		// Private Methods - Event Handlers
		/// <summary>
		/// Handles system color changes (including theme changes).
		/// Called on a background thread - must dispatch to UI thread.
		/// </summary>
		private void OnSystemColorValuesChanged(UISettings sender, object args)
		{
			// Only react if we're in System theme mode
			if (ThemeMode != ThemeMode.System)
			{
				return;
			}

			// Dispatch to UI thread for theme application
			// TryEnqueue returns false if the queue is shutting down, which is fine
			_dispatcherQueue?.TryEnqueue(() =>
			{
				_logger.LogInformation("System theme change detected. Reapplying theme.");
				ApplyTheme();
			});
		}
	}
}
