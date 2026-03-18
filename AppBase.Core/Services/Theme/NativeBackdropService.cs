using AppBase.Services.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;


 // Step 9 replaced ApplyBackdrop
namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Provides window backdrop effect management.
	/// Subscribes to INativeThemeService.ActualThemeChanged to keep the root background
	/// in sync when the OS or app theme changes.
	/// </summary>
	public class NativeBackdropService : INativeBackdropService
	{
		// Fields
		private readonly ILogger<NativeBackdropService> _logger;
		private readonly ISettingsService _settingsService;
		private readonly INativeThemeService _nativeThemeService;
		private Window? _window;
		private FrameworkElement? _rootElement;

		// Public Properties
		/// <summary>
		/// Gets whether the service has been initialized.
		/// </summary>
		public bool IsInitialized => _window != null && _rootElement != null;
		/// <summary>
		/// Gets or sets the current backdrop effect preference.
		/// </summary>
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
		public bool IsMicaSupported => MicaController.IsSupported();
		public bool IsAcrylicSupported => DesktopAcrylicController.IsSupported();

		// Constructor
		public NativeBackdropService(
			ILogger<NativeBackdropService> logger,
			ISettingsService settingsService,
			INativeThemeService nativeThemeService)
		{
			_logger = logger;
			_settingsService = settingsService;
			_nativeThemeService = nativeThemeService;

			// Subscribe now — UpdateRootElementBackground guards against null rootElement,
			// so firing before Initialize is safe.
			_nativeThemeService.ActualThemeChanged += OnActualThemeChanged;

			_logger.LogInformation("NativeBackdropService constructed.");
		}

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

			ApplyBackdrop();

			_logger.LogInformation(
				"NativeBackdropService initialized. Mica supported: {MicaSupported}, Acrylic supported: {AcrylicSupported}",
				IsMicaSupported, IsAcrylicSupported);
		}

		// Private Methods — Backdrop
		/// <summary>
		/// Applies the current backdrop mode to the window.
		/// Handles platform capability detection and graceful fallback.
		/// </summary>
		//private void ApplyBackdrop()
		//{
		//	if (_window == null)
		//	{
		//		_logger.LogWarning("ApplyBackdrop called before Initialize.");
		//		return;
		//	}

		//	SystemBackdrop? backdrop = BackdropMode switch
		//	{
		//		BackdropMode.Mica => IsMicaSupported ? new MicaBackdrop() : null,
		//		BackdropMode.MicaAlt => IsMicaSupported ? new MicaBackdrop { Kind = MicaKind.BaseAlt } : null,
		//		BackdropMode.Acrylic => IsAcrylicSupported ? new DesktopAcrylicBackdrop() : null,
		//		BackdropMode.None => null,
		//		_ => null
		//	};

		//	_window.SystemBackdrop = backdrop;

		//	ElementTheme currentTheme = _nativeThemeService.ActualTheme;
		//	UpdateRootElementBackground(currentTheme);

		//	if (backdrop == null && BackdropMode != BackdropMode.None)
		//	{
		//		_logger.LogWarning(
		//			"Backdrop {BackdropMode} not supported on this system. Falling back to solid color.",
		//			BackdropMode);
		//	}
		//	else
		//	{
		//		_logger.LogInformation("Backdrop applied: {BackdropMode}", BackdropMode);
		//	}
		//}
		private void ApplyBackdrop()
		{
			if (_window == null)
			{
				_logger.LogWarning("ApplyBackdrop called before Initialize.");
				return;
			}

			if (_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme)
			{
				_window.SystemBackdrop = null;
				_logger.LogInformation("ApplyBackdrop skipped — TheoryTheme is active.");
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

			ElementTheme currentTheme = _nativeThemeService.ActualTheme;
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
		// Replaced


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
					? Color.FromArgb(255, 243, 243, 243)
					: Color.FromArgb(255, 32, 32, 32);

				rootPanel.Background = new SolidColorBrush(backgroundColor);
			}

			_logger.LogDebug(
				"Root background updated. HasActiveBackdrop: {HasActiveBackdrop}, Theme: {Theme}",
				hasActiveBackdrop, theme);
		}

		// Event Handlers
		private void OnActualThemeChanged(object? sender, ElementTheme theme)
		{
			UpdateRootElementBackground(theme);
		}
	}
}