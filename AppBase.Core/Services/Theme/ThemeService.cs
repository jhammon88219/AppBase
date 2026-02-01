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
		// Fields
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

		// Constructor
		/// <summary>
		/// Initializes a new instance of the ThemeService.
		/// </summary>
		/// <param name="logger">The logger instance.</param>
		public ThemeService(ILogger<ThemeService> logger)
		{
			_logger = logger;
		}

		// Public Properties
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

		// Events
		public event EventHandler<ElementTheme>? ThemeChanged;
		public event EventHandler<bool>? HighContrastChanged;
		public event EventHandler<Color>? AccentColorChanged;

		// Public Methods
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

			IsInitialized = true;
			_logger.LogInformation("ThemeService initialized.");
		}

		// Private Methods (System Listners)
		private void SetupSystemListeners()
		{
			_uiSettings = new UISettings();
			_uiSettings.ColorValuesChanged += OnSystemColorsChanged;

			WindowId windowId = Win32Interop.GetWindowIdFromWindow(_hwnd);
			_themeSettings = Microsoft.UI.System.ThemeSettings.CreateForWindowId(windowId);
			_themeSettings.Changed += OnThemeSettingsChanged;

			_logger.LogDebug("System theme listeners attached.");
		}
		private void OnSystemColorsChanged(UISettings sender, object args)
		{
			_window?.DispatcherQueue.TryEnqueue(() =>
			{
				_logger.LogDebug("System colors changed.");

				if (_currentTheme == ThemeMode.System)
				{
					ApplyTheme();
				}

				if (!_useCustomAccentColor)
				{
					ApplyAccentColor();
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

		// Private Methods (Theme)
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

		// Private Methods (Backdrop)
		private void ApplyBackdrop()
		{
			if (_window == null)
			{
				return;
			}

			_logger.LogInformation("ApplyBackdrop called: {Backdrop}", _currentBackdrop);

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

		// Private Methods (Accent Color)
		private void ApplyAccentColor()
		{
			if (_window == null)
			{
				return;
			}

			Color accentColor = ActiveAccentColor;
			AccentColorShades shades = ColorHelper.GenerateAccentShades(accentColor);
			ResourceDictionary resources = Application.Current.Resources;

			// Standard accent fill brushes
			UpdateBrushColor(resources, "AccentFillColorDefaultBrush", accentColor);
			UpdateBrushColor(resources, "AccentFillColorSecondaryBrush", shades.Light1);
			UpdateBrushColor(resources, "AccentFillColorTertiaryBrush", shades.Light2);
			UpdateBrushColor(resources, "AccentFillColorDisabledBrush", shades.Dark2);

			// Accent text brushes
			UpdateBrushColor(resources, "AccentTextFillColorPrimaryBrush", shades.Light2);
			UpdateBrushColor(resources, "AccentTextFillColorSecondaryBrush", shades.Light1);
			UpdateBrushColor(resources, "AccentTextFillColorTertiaryBrush", accentColor);
			UpdateBrushColor(resources, "AccentTextFillColorDisabledBrush", shades.Dark2);

			// DatePicker/TimePicker selection highlight
			UpdateBrushColor(resources, "DatePickerFlyoutPresenterHighlightFill", accentColor);

			// TextBox/PasswordBox/RichEditBox/AutoSuggestBox focused underline
			UpdateTextControlElevationBrush(resources, accentColor);

			_logger.LogInformation("Accent color applied: UseCustom={UseCustom}, Color={Color}", _useCustomAccentColor, accentColor);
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
		private void UpdateTextControlElevationBrush(ResourceDictionary resources, Color accentColor)
		{
			// Update existing gradient brush so cached references see the change
			if (resources.TryGetValue("TextControlElevationBorderFocusedBrush", out object? existing)
				&& existing is LinearGradientBrush existingBrush
				&& existingBrush.GradientStops.Count >= 1)
			{
				existingBrush.GradientStops[0].Color = accentColor;
				return;
			}

			// Brush doesn't exist — create it
			Color strokeColor = ActualTheme == ElementTheme.Dark
				? Color.FromArgb(255, 69, 69, 69)
				: Color.FromArgb(255, 200, 200, 200);

			LinearGradientBrush elevationBrush = new LinearGradientBrush
			{
				MappingMode = BrushMappingMode.Absolute,
				StartPoint = new Windows.Foundation.Point(0, 0),
				EndPoint = new Windows.Foundation.Point(0, 2),
				RelativeTransform = new ScaleTransform { ScaleY = -1, CenterY = 0.5 }
			};

			elevationBrush.GradientStops.Add(new GradientStop { Offset = 1.0, Color = accentColor });
			elevationBrush.GradientStops.Add(new GradientStop { Offset = 1.0, Color = strokeColor });

			resources["TextControlElevationBorderFocusedBrush"] = elevationBrush;
		}
	}
}
