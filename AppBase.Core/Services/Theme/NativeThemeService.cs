using AppBase.Services.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.UI;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using System.Threading;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Provides window-level theme, backdrop, and accent color management.
	/// Uses FrameworkElement.ActualThemeChanged for reliable system theme detection,
	/// ElementTheme on root FrameworkElement for runtime switching,
	/// AppWindowTitleBar.PreferredTheme for caption button theming,
	/// and Application.Current.Resources overrides for custom accent colors.
	/// </summary>
	//public class NativeThemeService : INativeThemeService
	//{
	//	// Fields
	//	private readonly ILogger<NativeThemeService> _logger;
	//	private readonly ISettingsService _settingsService;

	//	// UI references (set during Initialize)
	//	private Window? _window;
	//	private FrameworkElement? _rootElement;

	//	// Cached state
	//	private ElementTheme _actualTheme = ElementTheme.Default;

	//	// Accent color state — cached system defaults for restore
	//	private bool _systemDefaultsSaved;
	//	private Color _originalAccent;
	//	private Color _originalDark1;
	//	private Color _originalDark2;
	//	private Color _originalDark3;
	//	private Color _originalLight1;
	//	private Color _originalLight2;
	//	private Color _originalLight3;
	//	private Timer? _accentDebounceTimer;

	//	// Constructor
	//	public NativeThemeService(ILogger<NativeThemeService> logger, ISettingsService settingsService)
	//	{
	//		_logger = logger;
	//		_settingsService = settingsService;

	//		_logger.LogInformation("NativeThemeService constructed.");
	//	}

	//	// Public Properties
	//	public bool IsInitialized => _window != null && _rootElement != null;
	//	public ThemeMode ThemeMode
	//	{
	//		get => _settingsService.Settings.ThemeMode;
	//		set
	//		{
	//			if (_settingsService.Settings.ThemeMode == value)
	//			{
	//				return;
	//			}

	//			_settingsService.Settings.ThemeMode = value;
	//			_logger.LogInformation("ThemeMode changed to {ThemeMode}", value);

	//			ApplyTheme();
	//		}
	//	}
	//	public BackdropMode BackdropMode
	//	{
	//		get => _settingsService.Settings.BackdropMode;
	//		set
	//		{
	//			if (_settingsService.Settings.BackdropMode == value)
	//			{
	//				return;
	//			}

	//			_settingsService.Settings.BackdropMode = value;
	//			_logger.LogInformation("BackdropMode changed to {BackdropMode}", value);

	//			ApplyBackdrop();
	//		}
	//	}
	//	public bool UseSystemAccentColor
	//	{
	//		get => _settingsService.Settings.UseSystemAccentColor;
	//		set
	//		{
	//			if (_settingsService.Settings.UseSystemAccentColor == value)
	//			{
	//				return;
	//			}

	//			_settingsService.Settings.UseSystemAccentColor = value;
	//			_logger.LogInformation("UseSystemAccentColor changed to {UseSystemAccentColor}", value);

	//			if (value)
	//			{
	//				RestoreSystemAccentColor();
	//			}
	//			else
	//			{
	//				ApplyAccentColorImmediate(CustomAccentColor);
	//			}
	//		}
	//	}
	//	public Color CustomAccentColor
	//	{
	//		get => AccentColorRamp.ParseHex(_settingsService.Settings.CustomAccentColorHex);
	//		set
	//		{
	//			string hex = AccentColorRamp.ToHex(value);

	//			if (_settingsService.Settings.CustomAccentColorHex == hex)
	//			{
	//				return;
	//			}

	//			_settingsService.Settings.CustomAccentColorHex = hex;

	//			// Only apply if we're actually using a custom accent color
	//			if (!UseSystemAccentColor)
	//			{
	//				ApplyAccentColorDebounced(value);
	//			}
	//		}
	//	}
	//	public ElementTheme ActualTheme => _actualTheme;
	//	public bool IsMicaSupported => MicaController.IsSupported();
	//	public bool IsAcrylicSupported => DesktopAcrylicController.IsSupported();

	//	// Events
	//	public event EventHandler<ElementTheme>? ActualThemeChanged;

	//	// Public Methods
	//	public void Initialize(Window window, FrameworkElement rootElement)
	//	{
	//		if (window == null)
	//		{
	//			_logger.LogError("Initialize called with null window.");
	//			throw new ArgumentNullException(nameof(window));
	//		}

	//		if (rootElement == null)
	//		{
	//			_logger.LogError("Initialize called with null rootElement.");
	//			throw new ArgumentNullException(nameof(rootElement));
	//		}

	//		_window = window;
	//		_rootElement = rootElement;

	//		// Hook ActualThemeChanged — fires on UI thread for BOTH system theme
	//		// changes and programmatic RequestedTheme changes.
	//		_rootElement.ActualThemeChanged += OnActualThemeChanged;

	//		// Set initial transparent caption button backgrounds for backdrop effects
	//		if (AppWindowTitleBar.IsCustomizationSupported())
	//		{
	//			_window.AppWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
	//			_window.AppWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
	//		}

	//		// Save system accent defaults before any overrides
	//		SaveSystemAccentDefaults();

	//		// Apply saved preferences
	//		ApplyTheme();
	//		ApplyBackdrop();

	//		// Apply custom accent color if user had it configured
	//		if (!UseSystemAccentColor)
	//		{
	//			ApplyAccentColorImmediate(CustomAccentColor);
	//		}

	//		_logger.LogInformation(
	//			"NativeThemeService initialized. Mica supported: {MicaSupported}, Acrylic supported: {AcrylicSupported}",
	//			IsMicaSupported, IsAcrylicSupported);
	//	}

	//	// Private Methods - Theme
	//	/// <summary>
	//	/// Applies the current theme mode to the root element.
	//	/// Setting ElementTheme.Default tells WinUI to follow the system theme natively,
	//	/// which triggers ActualThemeChanged when the OS theme changes.
	//	/// </summary>
	//	private void ApplyTheme()
	//	{
	//		if (_rootElement == null)
	//		{
	//			_logger.LogWarning("ApplyTheme called before Initialize.");
	//			return;
	//		}

	//		ElementTheme themeToApply = ThemeMode switch
	//		{
	//			ThemeMode.Light => ElementTheme.Light,
	//			ThemeMode.Dark => ElementTheme.Dark,
	//			ThemeMode.System => ElementTheme.Default,
	//			_ => ElementTheme.Default
	//		};

	//		_rootElement.RequestedTheme = themeToApply;

	//		_logger.LogInformation("ApplyTheme set RequestedTheme to {Theme}", themeToApply);
	//	}

	//	/// <summary>
	//	/// Handles all theme-dependent updates when the actual resolved theme changes.
	//	/// Fires for both system theme changes (when in System mode) and programmatic switches.
	//	/// Already on the UI thread — no DispatcherQueue marshaling needed.
	//	/// </summary>
	//	private void OnActualThemeChanged(FrameworkElement sender, object args)
	//	{
	//		ElementTheme newTheme = sender.ActualTheme;

	//		_logger.LogInformation("ActualThemeChanged fired. New theme: {Theme}", newTheme);

	//		if (_actualTheme != newTheme)
	//		{
	//			_actualTheme = newTheme;

	//			UpdateCaptionButtonTheme(newTheme);
	//			UpdateRootElementBackground(newTheme);

	//			ActualThemeChanged?.Invoke(this, newTheme);
	//		}
	//	}

	//	/// <summary>
	//	/// Updates caption button foreground/background to match the current theme.
	//	/// Uses AppWindowTitleBar.PreferredTheme (SDK 1.7+).
	//	/// </summary>
	//	private void UpdateCaptionButtonTheme(ElementTheme theme)
	//	{
	//		if (_window == null || !AppWindowTitleBar.IsCustomizationSupported())
	//		{
	//			return;
	//		}

	//		AppWindowTitleBar titleBar = _window.AppWindow.TitleBar;

	//		titleBar.PreferredTheme = theme switch
	//		{
	//			ElementTheme.Dark => TitleBarTheme.Dark,
	//			ElementTheme.Light => TitleBarTheme.Light,
	//			_ => TitleBarTheme.UseDefaultAppMode
	//		};

	//		titleBar.ButtonBackgroundColor = Colors.Transparent;
	//		titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;

	//		_logger.LogInformation("Caption button theme updated to match {Theme}", theme);
	//	}

	//	// Private Methods - Accent Color
	//	/// <summary>
	//	/// Saves the system-provided accent color defaults before any overrides.
	//	/// Uses UISettings to read the actual OS-level accent colors, which is more
	//	/// robust than reading Application.Resources since it always returns real system values.
	//	/// </summary>
	//	private void SaveSystemAccentDefaults()
	//	{
	//		if (_systemDefaultsSaved)
	//		{
	//			return;
	//		}

	//		try
	//		{
	//			UISettings uiSettings = new UISettings();

	//			_originalAccent = uiSettings.GetColorValue(UIColorType.Accent);
	//			_originalDark1 = uiSettings.GetColorValue(UIColorType.AccentDark1);
	//			_originalDark2 = uiSettings.GetColorValue(UIColorType.AccentDark2);
	//			_originalDark3 = uiSettings.GetColorValue(UIColorType.AccentDark3);
	//			_originalLight1 = uiSettings.GetColorValue(UIColorType.AccentLight1);
	//			_originalLight2 = uiSettings.GetColorValue(UIColorType.AccentLight2);
	//			_originalLight3 = uiSettings.GetColorValue(UIColorType.AccentLight3);

	//			_systemDefaultsSaved = true;

	//			_logger.LogInformation(
	//				"System accent defaults saved. Base: {Accent}",
	//				AccentColorRamp.ToHex(_originalAccent));
	//		}
	//		catch (Exception ex)
	//		{
	//			_logger.LogWarning(ex, "Could not read system accent colors. Revert to system may not work.");
	//		}
	//	}

	//	/// <summary>
	//	/// Applies a custom accent color immediately (no debounce).
	//	/// Used for initial load and when toggling UseSystemAccentColor off.
	//	/// </summary>
	//	private void ApplyAccentColorImmediate(Color accent)
	//	{
	//		if (_rootElement == null)
	//		{
	//			_logger.LogWarning("ApplyAccentColorImmediate called before Initialize.");
	//			return;
	//		}

	//		AccentRamp ramp = AccentColorRamp.Generate(accent);
	//		WriteAccentResources(ramp);
	//		ForceThemeRefresh();

	//		_logger.LogInformation("Custom accent color applied: {Color}", AccentColorRamp.ToHex(accent));
	//	}

	//	/// <summary>
	//	/// Applies a custom accent color with 200ms debounce.
	//	/// Used during ColorPicker drag to avoid excessive theme refreshes.
	//	/// The timer fires on a thread pool thread, so we dispatch back to UI.
	//	/// </summary>
	//	private void ApplyAccentColorDebounced(Color accent)
	//	{
	//		_accentDebounceTimer?.Dispose();
	//		_accentDebounceTimer = new Timer(_ =>
	//		{
	//			_rootElement?.DispatcherQueue?.TryEnqueue(() =>
	//			{
	//				ApplyAccentColorImmediate(accent);
	//			});
	//		}, null, 200, Timeout.Infinite);
	//	}

	//	/// <summary>
	//	/// Restores the original system accent colors.
	//	/// Writes cached system defaults back into Application.Resources
	//	/// and forces a theme refresh so controls pick up the change.
	//	/// </summary>
	//	private void RestoreSystemAccentColor()
	//	{
	//		if (_rootElement == null)
	//		{
	//			_logger.LogWarning("RestoreSystemAccentColor called before Initialize.");
	//			return;
	//		}

	//		if (!_systemDefaultsSaved)
	//		{
	//			_logger.LogWarning("Cannot restore system accent — defaults were never saved.");
	//			return;
	//		}

	//		AccentRamp systemRamp = new AccentRamp
	//		{
	//			Base = _originalAccent,
	//			Dark1 = _originalDark1,
	//			Dark2 = _originalDark2,
	//			Dark3 = _originalDark3,
	//			Light1 = _originalLight1,
	//			Light2 = _originalLight2,
	//			Light3 = _originalLight3
	//		};

	//		WriteAccentResources(systemRamp);
	//		ForceThemeRefresh();

	//		_logger.LogInformation("System accent color restored.");
	//	}

	//	/// <summary>
	//	/// Writes all seven accent color values into Application.Current.Resources.
	//	/// These must be Color values (not SolidColorBrush) — WinUI resolves them
	//	/// through the chain: SystemAccentColor → AccentFillColor brushes → control templates.
	//	/// </summary>
	//	private static void WriteAccentResources(AccentRamp ramp)
	//	{
	//		ResourceDictionary resources = Application.Current.Resources;

	//		resources["SystemAccentColor"] = ramp.Base;
	//		resources["SystemAccentColorDark1"] = ramp.Dark1;
	//		resources["SystemAccentColorDark2"] = ramp.Dark2;
	//		resources["SystemAccentColorDark3"] = ramp.Dark3;
	//		resources["SystemAccentColorLight1"] = ramp.Light1;
	//		resources["SystemAccentColorLight2"] = ramp.Light2;
	//		resources["SystemAccentColorLight3"] = ramp.Light3;
	//	}

	//	/// <summary>
	//	/// Forces WinUI to re-resolve all {ThemeResource} bindings by toggling RequestedTheme.
	//	/// Required because writing to Application.Current.Resources does not trigger
	//	/// automatic resource re-evaluation (microsoft-ui-xaml#6394).
	//	/// The toggle is synchronous on the UI thread — no visible flash occurs.
	//	/// </summary>
	//	private void ForceThemeRefresh()
	//	{
	//		if (_rootElement == null)
	//		{
	//			return;
	//		}

	//		ElementTheme current = _rootElement.RequestedTheme;

	//		// Toggle to a different theme and back to force {ThemeResource} re-evaluation
	//		_rootElement.RequestedTheme = current == ElementTheme.Dark
	//			? ElementTheme.Light
	//			: ElementTheme.Dark;

	//		_rootElement.RequestedTheme = current;
	//	}

	//	// Private Methods - Backdrop
	//	/// <summary>
	//	/// Applies the current backdrop mode to the window.
	//	/// Handles platform capability detection and graceful fallback.
	//	/// </summary>
	//	private void ApplyBackdrop()
	//	{
	//		if (_window == null)
	//		{
	//			_logger.LogWarning("ApplyBackdrop called before Initialize.");
	//			return;
	//		}

	//		SystemBackdrop? backdrop = BackdropMode switch
	//		{
	//			BackdropMode.Mica => IsMicaSupported ? new MicaBackdrop() : null,
	//			BackdropMode.MicaAlt => IsMicaSupported ? new MicaBackdrop { Kind = MicaKind.BaseAlt } : null,
	//			BackdropMode.Acrylic => IsAcrylicSupported ? new DesktopAcrylicBackdrop() : null,
	//			BackdropMode.None => null,
	//			_ => null
	//		};

	//		_window.SystemBackdrop = backdrop;

	//		ElementTheme currentTheme = _rootElement?.ActualTheme ?? ElementTheme.Default;
	//		UpdateRootElementBackground(currentTheme);

	//		if (backdrop == null && BackdropMode != BackdropMode.None)
	//		{
	//			_logger.LogWarning(
	//				"Backdrop {BackdropMode} not supported on this system. Falling back to solid color.",
	//				BackdropMode);
	//		}
	//		else
	//		{
	//			_logger.LogInformation("Backdrop applied: {BackdropMode}", BackdropMode);
	//		}
	//	}

	//	/// <summary>
	//	/// Manages root element background for the microsoft-ui-xaml#8249 workaround.
	//	/// When a backdrop effect is active, background must be null for transparency.
	//	/// When no backdrop is active, an explicit background is required for theme switching.
	//	/// </summary>
	//	private void UpdateRootElementBackground(ElementTheme theme)
	//	{
	//		if (_rootElement is not Panel rootPanel)
	//		{
	//			_logger.LogWarning("Root element is not a Panel, cannot set background.");
	//			return;
	//		}

	//		bool hasActiveBackdrop = BackdropMode switch
	//		{
	//			BackdropMode.Mica => IsMicaSupported,
	//			BackdropMode.MicaAlt => IsMicaSupported,
	//			BackdropMode.Acrylic => IsAcrylicSupported,
	//			BackdropMode.None => false,
	//			_ => false
	//		};

	//		if (hasActiveBackdrop)
	//		{
	//			rootPanel.Background = null;
	//		}
	//		else
	//		{
	//			Color backgroundColor = theme == ElementTheme.Light
	//				? Color.FromArgb(255, 243, 243, 243)  // #F3F3F3 - Light theme
	//				: Color.FromArgb(255, 32, 32, 32);    // #202020 - Dark theme

	//			rootPanel.Background = new SolidColorBrush(backgroundColor);
	//		}

	//		_logger.LogDebug(
	//			"Root background updated. HasActiveBackdrop: {HasActiveBackdrop}, Theme: {Theme}",
	//			hasActiveBackdrop, theme);
	//	}
	//}











	/// <summary>
	/// Provides window-level theme, backdrop, and accent color management.
	/// Uses FrameworkElement.ActualThemeChanged for reliable system theme detection,
	/// ElementTheme on root FrameworkElement for runtime switching,
	/// AppWindowTitleBar.PreferredTheme for caption button theming,
	/// and Application.Current.Resources overrides for custom accent colors.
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

		// Accent color state — cached system defaults for restore
		private bool _systemDefaultsSaved;
		private Color _originalAccent;
		private Color _originalDark1;
		private Color _originalDark2;
		private Color _originalDark3;
		private Color _originalLight1;
		private Color _originalLight2;
		private Color _originalLight3;
		private Timer? _accentDebounceTimer;

		// Track whether a custom accent is currently active (for theme change reapply)
		private bool _isCustomAccentActive;
		private AccentRamp _activeRamp;

		// Constructor
		public NativeThemeService(ILogger<NativeThemeService> logger, ISettingsService settingsService)
		{
			_logger = logger;
			_settingsService = settingsService;

			_logger.LogInformation("NativeThemeService constructed.");
		}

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

				if (value)
				{
					RestoreSystemAccentColor();
				}
				else
				{
					ApplyAccentColorImmediate(CustomAccentColor);
				}
			}
		}
		public Color CustomAccentColor
		{
			get => AccentColorRamp.ParseHex(_settingsService.Settings.CustomAccentColorHex);
			set
			{
				string hex = AccentColorRamp.ToHex(value);

				if (_settingsService.Settings.CustomAccentColorHex == hex)
				{
					return;
				}

				_settingsService.Settings.CustomAccentColorHex = hex;

				// Only apply if we're actually using a custom accent color
				if (!UseSystemAccentColor)
				{
					ApplyAccentColorDebounced(value);
				}
			}
		}
		public ElementTheme ActualTheme => _actualTheme;
		public bool IsMicaSupported => MicaController.IsSupported();
		public bool IsAcrylicSupported => DesktopAcrylicController.IsSupported();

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

			// Save system accent defaults before any overrides
			SaveSystemAccentDefaults();

			// Apply saved preferences
			ApplyTheme();
			ApplyBackdrop();

			// Apply custom accent color if user had it configured
			if (!UseSystemAccentColor)
			{
				ApplyAccentColorImmediate(CustomAccentColor);
			}

			_logger.LogInformation(
				"NativeThemeService initialized. Mica supported: {MicaSupported}, Acrylic supported: {AcrylicSupported}",
				IsMicaSupported, IsAcrylicSupported);
		}

		// Private Methods - Theme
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

				// When a custom accent is active, reapply the brush-level overrides
				// because Light and Dark themes use different accent shades for controls.
				if (_isCustomAccentActive)
				{
					WriteAccentBrushResources(_activeRamp, newTheme);
				}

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

		// Private Methods - Accent Color
		/// <summary>
		/// Saves the system-provided accent color defaults before any overrides.
		/// Uses UISettings to read the actual OS-level accent colors, which is more
		/// robust than reading Application.Resources since it always returns real system values.
		/// </summary>
		private void SaveSystemAccentDefaults()
		{
			if (_systemDefaultsSaved)
			{
				return;
			}

			try
			{
				UISettings uiSettings = new UISettings();

				_originalAccent = uiSettings.GetColorValue(UIColorType.Accent);
				_originalDark1 = uiSettings.GetColorValue(UIColorType.AccentDark1);
				_originalDark2 = uiSettings.GetColorValue(UIColorType.AccentDark2);
				_originalDark3 = uiSettings.GetColorValue(UIColorType.AccentDark3);
				_originalLight1 = uiSettings.GetColorValue(UIColorType.AccentLight1);
				_originalLight2 = uiSettings.GetColorValue(UIColorType.AccentLight2);
				_originalLight3 = uiSettings.GetColorValue(UIColorType.AccentLight3);

				_systemDefaultsSaved = true;

				_logger.LogInformation(
					"System accent defaults saved. Base: {Accent}",
					AccentColorRamp.ToHex(_originalAccent));
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Could not read system accent colors. Revert to system may not work.");
			}
		}

		/// <summary>
		/// Applies a custom accent color immediately (no debounce).
		/// Used for initial load and when toggling UseSystemAccentColor off.
		/// </summary>
		private void ApplyAccentColorImmediate(Color accent)
		{
			if (_rootElement == null)
			{
				_logger.LogWarning("ApplyAccentColorImmediate called before Initialize.");
				return;
			}

			AccentRamp ramp = AccentColorRamp.Generate(accent);
			ElementTheme currentTheme = _rootElement.ActualTheme;

			// Write Color-level resources (base keys)
			WriteAccentColorResources(ramp);

			// Write Brush-level resources (what controls actually bind to).
			// Required because WinUI 3's Color→Brush chain is broken (microsoft-ui-xaml#6394).
			WriteAccentBrushResources(ramp, currentTheme);

			// Track active ramp so we can reapply brushes on theme change
			_isCustomAccentActive = true;
			_activeRamp = ramp;

			// Force controls to re-resolve their {ThemeResource} bindings
			ForceThemeRefresh();

			_logger.LogInformation("Custom accent color applied: {Color}", AccentColorRamp.ToHex(accent));
		}

		/// <summary>
		/// Applies a custom accent color with 200ms debounce.
		/// Used during ColorPicker drag to avoid excessive theme refreshes.
		/// The timer fires on a thread pool thread, so we dispatch back to UI.
		/// </summary>
		private void ApplyAccentColorDebounced(Color accent)
		{
			_accentDebounceTimer?.Dispose();
			_accentDebounceTimer = new Timer(_ =>
			{
				_rootElement?.DispatcherQueue?.TryEnqueue(() =>
				{
					ApplyAccentColorImmediate(accent);
				});
			}, null, 200, Timeout.Infinite);
		}

		/// <summary>
		/// Restores the original system accent colors.
		/// Writes cached system defaults back into Application.Resources
		/// and forces a theme refresh so controls pick up the change.
		/// </summary>
		private void RestoreSystemAccentColor()
		{
			if (_rootElement == null)
			{
				_logger.LogWarning("RestoreSystemAccentColor called before Initialize.");
				return;
			}

			if (!_systemDefaultsSaved)
			{
				_logger.LogWarning("Cannot restore system accent — defaults were never saved.");
				return;
			}

			AccentRamp systemRamp = new AccentRamp
			{
				Base = _originalAccent,
				Dark1 = _originalDark1,
				Dark2 = _originalDark2,
				Dark3 = _originalDark3,
				Light1 = _originalLight1,
				Light2 = _originalLight2,
				Light3 = _originalLight3
			};

			ElementTheme currentTheme = _rootElement.ActualTheme;

			WriteAccentColorResources(systemRamp);
			WriteAccentBrushResources(systemRamp, currentTheme);

			_isCustomAccentActive = false;

			ForceThemeRefresh();

			_logger.LogInformation("System accent color restored.");
		}

		/// <summary>
		/// Writes all seven accent Color values into Application.Current.Resources.
		/// These are the base keys that WinUI's brush definitions reference.
		/// </summary>
		private static void WriteAccentColorResources(AccentRamp ramp)
		{
			ResourceDictionary resources = Application.Current.Resources;

			resources["SystemAccentColor"] = ramp.Base;
			resources["SystemAccentColorDark1"] = ramp.Dark1;
			resources["SystemAccentColorDark2"] = ramp.Dark2;
			resources["SystemAccentColorDark3"] = ramp.Dark3;
			resources["SystemAccentColorLight1"] = ramp.Light1;
			resources["SystemAccentColorLight2"] = ramp.Light2;
			resources["SystemAccentColorLight3"] = ramp.Light3;
		}

		/// <summary>
		/// Writes accent SolidColorBrush resources that controls directly bind to.
		/// Required because WinUI 3's Color→Brush resolution chain is broken
		/// (microsoft-ui-xaml#6394) — Color-level overrides alone don't propagate.
		///
		/// Light and Dark themes use different shades for contrast:
		///   Dark theme:  controls use Light shades (Light2 = default, Light3 = hover, Light1 = pressed)
		///   Light theme: controls use Dark shades  (Dark1 = default, Dark2 = hover, Dark3 = pressed)
		///
		/// Must be called again whenever the actual theme changes.
		/// </summary>
		private static void WriteAccentBrushResources(AccentRamp ramp, ElementTheme theme)
		{
			ResourceDictionary resources = Application.Current.Resources;

			Color defaultFill;
			Color secondaryFill;
			Color tertiaryFill;

			if (theme == ElementTheme.Dark)
			{
				defaultFill = ramp.Light2;
				secondaryFill = ramp.Light3;
				tertiaryFill = ramp.Light1;
			}
			else
			{
				// Light theme (or fallback)
				defaultFill = ramp.Dark1;
				secondaryFill = ramp.Dark2;
				tertiaryFill = ramp.Dark3;
			}

			// Primary accent fill — used by checked ToggleSwitch, selected RadioButton,
			// NavigationView selection indicator, Slider thumb, CheckBox checked state, etc.
			resources["AccentFillColorDefaultBrush"] = new SolidColorBrush(defaultFill);

			// Hover state — slightly lighter/darker than default
			resources["AccentFillColorSecondaryBrush"] = new SolidColorBrush(ColorWithAlpha(secondaryFill, 0.9));

			// Pressed state
			resources["AccentFillColorTertiaryBrush"] = new SolidColorBrush(ColorWithAlpha(tertiaryFill, 0.8));

			// Text on accent backgrounds (hyperlinks, etc.)
			resources["AccentTextFillColorPrimaryBrush"] = new SolidColorBrush(defaultFill);
			resources["AccentTextFillColorSecondaryBrush"] = new SolidColorBrush(secondaryFill);
			resources["AccentTextFillColorTertiaryBrush"] = new SolidColorBrush(tertiaryFill);

			// Legacy brush key — still used by some controls
			resources["SystemControlHighlightAccentBrush"] = new SolidColorBrush(ramp.Base);
		}

		/// <summary>
		/// Creates a color with modified alpha (opacity).
		/// Used for hover/pressed states that need semi-transparent accent.
		/// </summary>
		private static Color ColorWithAlpha(Color color, double opacity)
		{
			return Color.FromArgb((byte)(255 * opacity), color.R, color.G, color.B);
		}

		/// <summary>
		/// Forces WinUI to re-resolve all {ThemeResource} bindings by toggling RequestedTheme.
		/// Required because writing to Application.Current.Resources does not trigger
		/// automatic resource re-evaluation (microsoft-ui-xaml#6394).
		/// The toggle is synchronous on the UI thread — no visible flash occurs.
		/// </summary>
		private void ForceThemeRefresh()
		{
			if (_rootElement == null)
			{
				return;
			}

			ElementTheme current = _rootElement.RequestedTheme;

			// Toggle to a different theme and back to force {ThemeResource} re-evaluation.
			// Always toggle between Light and Dark explicitly — toggling to/from Default
			// may not reliably trigger re-evaluation if the resolved theme doesn't change.
			if (current == ElementTheme.Dark)
			{
				_rootElement.RequestedTheme = ElementTheme.Light;
			}
			else
			{
				_rootElement.RequestedTheme = ElementTheme.Dark;
			}

			_rootElement.RequestedTheme = current;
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
				Color backgroundColor = theme == ElementTheme.Light
					? Color.FromArgb(255, 243, 243, 243)  // #F3F3F3 - Light theme
					: Color.FromArgb(255, 32, 32, 32);    // #202020 - Dark theme

				rootPanel.Background = new SolidColorBrush(backgroundColor);
			}

			_logger.LogDebug(
				"Root background updated. HasActiveBackdrop: {HasActiveBackdrop}, Theme: {Theme}",
				hasActiveBackdrop, theme);
		}
	}
}

// To Do:
// Accent is remembered, just not applied to controls.
// 