using Microsoft.Extensions.Logging;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;
using Windows.UI.ViewManagement;
using WinRT.Interop;

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Provides complete control over the application's visual appearance including
	/// theme mode, backdrop effects, accent colors, and system theme synchronization.
	/// </summary>
	public class ThemeService : IThemeService
	{
		private readonly ILogger<ThemeService> _logger;
		private Window? _window;
		private FrameworkElement? _rootElement;
		private IntPtr _hwnd;
		private UISettings? _uiSettings;
		private Microsoft.UI.System.ThemeSettings? _themeSettings;
		private ThemeMode _currentTheme = ThemeMode.System;
		private BackdropType _currentBackdrop = BackdropType.Mica;
		private bool _useCustomAccentColor;
		private Color _customAccentColor = Colors.Blue;

		/// <summary>
		/// Initializes a new instance of the ThemeService.
		/// </summary>
		/// <param name="logger">The logger instance.</param>
		public ThemeService(ILogger<ThemeService> logger)
		{
			_logger = logger;
		}

		public bool IsInitialized { get; private set; }
		public ThemeMode CurrentTheme
		{
			get => _currentTheme;
			set
			{
				if (_currentTheme != value)
				{
					_currentTheme = value;
					ApplyTheme();
				}
			}
		}
		public ElementTheme ActualTheme => _rootElement?.ActualTheme ?? ElementTheme.Default;
		public bool IsDarkTheme => ActualTheme == ElementTheme.Dark;
		public BackdropType CurrentBackdrop
		{
			get => _currentBackdrop;
			set
			{
				if (_currentBackdrop != value)
				{
					_currentBackdrop = value;
					ApplyBackdrop();
				}
			}
		}
		public bool IsHighContrastActive => _themeSettings?.HighContrast ?? false;
		public bool UseCustomAccentColor
		{
			get => _useCustomAccentColor;
			set
			{
				if (_useCustomAccentColor != value)
				{
					_useCustomAccentColor = value;
					ApplyAccentColor();
				}
			}
		}
		public Color CustomAccentColor
		{
			get => _customAccentColor;
			set
			{
				if (_customAccentColor != value)
				{
					_customAccentColor = value;
					if (_useCustomAccentColor)
					{
						ApplyAccentColor();
					}
				}
			}
		}
		public Color ActiveAccentColor
		{
			get
			{
				if (_useCustomAccentColor)
				{
					return _customAccentColor;
				}
				return _uiSettings?.GetColorValue(UIColorType.Accent) ?? Colors.Blue;
			}
		}
		public event EventHandler<ElementTheme>? ThemeChanged;
		public event EventHandler<bool>? HighContrastChanged;
		public event EventHandler<Color>? AccentColorChanged;
		public void Initialize(Window window)
		{
			if (IsInitialized)
			{
				_logger.LogWarning("ThemeService.Initialize called when already initialized.");
				return;
			}

			if (window == null)
			{
				_logger.LogError("ThemeService.Initialize called with null window.");
				throw new ArgumentNullException(nameof(window));
			}

			_window = window;
			_hwnd = WindowNative.GetWindowHandle(window);

			if (window.Content is FrameworkElement rootElement)
			{
				_rootElement = rootElement;
			}
			else
			{
				_logger.LogError("Window.Content is not a FrameworkElement.");
				throw new InvalidOperationException("Window.Content must be a FrameworkElement.");
			}

			// Set up system change listeners
			SetupSystemListeners();

			// Apply initial settings
			ApplyTheme();
			ApplyBackdrop();
			ApplyAccentColor();

			// Extend content into title bar
			_window.ExtendsContentIntoTitleBar = true;

			// TEMP: Test accent color switching
			_ = TestAccentColorAsync();

			IsInitialized = true;
			_logger.LogInformation("ThemeService initialized.");
		}
		private void SetupSystemListeners()
		{
			// Listen for system theme/accent changes
			_uiSettings = new UISettings();
			_uiSettings.ColorValuesChanged += OnSystemColorsChanged;

			// Listen for High Contrast changes
			WindowId windowId = Win32Interop.GetWindowIdFromWindow(_hwnd);
			_themeSettings = Microsoft.UI.System.ThemeSettings.CreateForWindowId(windowId);
			_themeSettings.Changed += OnThemeSettingsChanged;

			_logger.LogDebug("System theme listeners attached.");
		}
		private void OnSystemColorsChanged(UISettings sender, object args)
		{
			// This fires on a background thread, need to dispatch to UI thread
			_window?.DispatcherQueue.TryEnqueue(() =>
			{
				_logger.LogDebug("System colors changed.");

				// If following system theme, reapply
				if (_currentTheme == ThemeMode.System)
				{
					ApplyTheme();
				}

				// If using system accent, notify listeners
				if (!_useCustomAccentColor)
				{
					AccentColorChanged?.Invoke(this, ActiveAccentColor);
				}
			});
		}
		private void OnThemeSettingsChanged(Microsoft.UI.System.ThemeSettings sender, object args)
		{
			_window?.DispatcherQueue.TryEnqueue(() =>
			{
				_logger.LogDebug("ThemeSettings changed. HighContrast: {HC}", sender.HighContrast);
				HighContrastChanged?.Invoke(this, sender.HighContrast);
			});
		}
		private void ApplyTheme()
		{
			if (_rootElement == null)
			{
				return;
			}

			ElementTheme targetTheme = _currentTheme switch
			{
				ThemeMode.Light => ElementTheme.Light,
				ThemeMode.Dark => ElementTheme.Dark,
				ThemeMode.System => ElementTheme.Default,
				_ => ElementTheme.Default
			};

			_rootElement.RequestedTheme = targetTheme;

			// Sync title bar
			bool isDark = targetTheme == ElementTheme.Dark ||
						  (targetTheme == ElementTheme.Default && IsSystemDarkTheme());
			SetTitleBarTheme(isDark);

			_logger.LogInformation("Theme applied: {Mode} -> {Actual}", _currentTheme, _rootElement.ActualTheme);
			ThemeChanged?.Invoke(this, _rootElement.ActualTheme);
		}
		private bool IsSystemDarkTheme()
		{
			if (_uiSettings == null)
			{
				return false;
			}
			Color bg = _uiSettings.GetColorValue(UIColorType.Background);
			return bg == Colors.Black;
		}
		private void SetTitleBarTheme(bool useDarkMode)
		{
			int value = useDarkMode ? 1 : 0;
			int result = NativeMethods.DwmSetWindowAttribute(
				_hwnd,
				NativeMethods.DWMWA_USE_IMMERSIVE_DARK_MODE,
				ref value,
				sizeof(int));

			if (result != 0)
			{
				_logger.LogWarning("DwmSetWindowAttribute returned: {Result}", result);
			}
		}
		private void ApplyBackdrop()
		{
			if (_window == null)
			{
				return;
			}

			_window.SystemBackdrop = _currentBackdrop switch
			{
				BackdropType.Mica => new MicaBackdrop(),
				BackdropType.MicaAlt => new MicaBackdrop { Kind = Microsoft.UI.Composition.SystemBackdrops.MicaKind.BaseAlt },
				BackdropType.Acrylic => new DesktopAcrylicBackdrop(),
				BackdropType.None => null,
				_ => null
			};

			_logger.LogInformation("Backdrop applied: {Backdrop}", _currentBackdrop);
		}
		private void ApplyAccentColor()
		{
			if (_window == null)
			{
				return;
			}

			Color accentColor = ActiveAccentColor;
			AccentColorShades shades = ColorHelper.GenerateAccentShades(accentColor);

			var resources = Application.Current.Resources;

			// Update existing brushes instead of replacing them
			UpdateBrushColor(resources, "AccentFillColorDefaultBrush", accentColor);
			UpdateBrushColor(resources, "AccentFillColorSecondaryBrush", shades.Light1);
			UpdateBrushColor(resources, "AccentFillColorTertiaryBrush", shades.Light2);
			UpdateBrushColor(resources, "AccentFillColorDisabledBrush", shades.Dark2);

			UpdateBrushColor(resources, "AccentTextFillColorPrimaryBrush", shades.Light2);
			UpdateBrushColor(resources, "AccentTextFillColorSecondaryBrush", shades.Light1);
			UpdateBrushColor(resources, "AccentTextFillColorTertiaryBrush", accentColor);
			UpdateBrushColor(resources, "AccentTextFillColorDisabledBrush", shades.Dark2);

			// UpdateBrushColor(resources, "TextControlFocusedBorderBrush", accentColor); // does nothing i can see as of now.
			// UpdateBrushColor(resources, "TextControlBorderBrushFocused", accentColor); // Causes whole border to change color

			// Debug: verify it worked
			if (resources["AccentFillColorDefaultBrush"] is SolidColorBrush debugBrush)
			{
				_logger.LogDebug("AccentFillColorDefaultBrush color is: {Color}", debugBrush.Color);
			}

			_logger.LogInformation("Accent color applied: UseCustom={UseCustom}, Color={Color}",
				_useCustomAccentColor, accentColor);

			AccentColorChanged?.Invoke(this, accentColor);
		}

		private void UpdateBrushColor(ResourceDictionary resources, string key, Color color)
		{
			if (resources.TryGetValue(key, out object? value) && value is SolidColorBrush brush)
			{
				brush.Color = color;
			}
			else
			{
				// Brush doesn't exist yet, create it
				resources[key] = new SolidColorBrush(color);
			}
		}

		private async System.Threading.Tasks.Task TestAccentColorAsync()
		{
			await System.Threading.Tasks.Task.Delay(2000);
			_logger.LogInformation("TEST: Setting custom accent to Red...");
			CustomAccentColor = Colors.Red;
			UseCustomAccentColor = true;

			await System.Threading.Tasks.Task.Delay(2000);
			_logger.LogInformation("TEST: Setting custom accent to Green...");
			CustomAccentColor = Colors.Green;

			await System.Threading.Tasks.Task.Delay(2000);
			_logger.LogInformation("TEST: Setting custom accent to Blue...");
			CustomAccentColor = Colors.Blue;

			await System.Threading.Tasks.Task.Delay(2000);
			_logger.LogInformation("TEST: Switching back to system accent...");
			UseCustomAccentColor = false;

			_logger.LogInformation("TEST: Accent color test complete.");
		}
	}
}
