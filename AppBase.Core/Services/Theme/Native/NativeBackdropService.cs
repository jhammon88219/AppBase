using AppBase.Services.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;

namespace AppBase.Core.Services.Theme.Native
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
		public bool IsInitialized => _window != null && _rootElement != null;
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
		public void Reapply()
		{
			ApplyBackdrop();
		}

		// Private Helpers


		// Step 4 Replace - Commented out UpdateRootElementBackground(currentTheme);
		private void ApplyBackdropOLD()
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
			// UpdateRootElementBackground(currentTheme);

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
		// With
		private void ApplyBackdrop()
		{
			if (_window == null)
			{
				_logger.LogWarning("ApplyBackdrop called before Initialize.");
				return;
			}

			// Changed: backdrop effects only apply in Backdrop mode
			if (_nativeThemeService.ThemeMode != ThemeMode.Backdrop)
			{
				_window.SystemBackdrop = null;

				// TheoryTheme manages its own root background — don't touch it
				if (_nativeThemeService.ThemeMode != ThemeMode.TheoryTheme)
				{
					ElementTheme currentTheme = _nativeThemeService.ActualTheme;
					SetSolidFallbackBackground(currentTheme);
				}

				_logger.LogInformation("ApplyBackdrop skipped — ThemeMode is {ThemeMode}, no backdrop effects.", _nativeThemeService.ThemeMode);
				return;
			}

			// ThemeMode is Backdrop — apply the selected backdrop effect
			SystemBackdrop? backdrop = BackdropMode switch
			{
				BackdropMode.Mica => IsMicaSupported ? new MicaBackdrop() : null,
				BackdropMode.MicaAlt => IsMicaSupported ? new MicaBackdrop { Kind = MicaKind.BaseAlt } : null,
				BackdropMode.Acrylic => IsAcrylicSupported ? new DesktopAcrylicBackdrop() : null,
				BackdropMode.None => null,
				_ => null
			};

			_window.SystemBackdrop = backdrop;

			bool hasActiveBackdrop = backdrop != null;

			if (hasActiveBackdrop)
			{
				// Transparent root so the system backdrop shows through
				if (_rootElement is Panel rootPanel)
				{
					rootPanel.Background = null;
				}
			}
			else
			{
				ElementTheme currentTheme = _nativeThemeService.ActualTheme;
				SetSolidFallbackBackground(currentTheme);
			}

			if (!hasActiveBackdrop && BackdropMode != BackdropMode.None)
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


		// Step 5 Replace
		private void UpdateRootElementBackgroundOLD(ElementTheme theme)
		{
			if (_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme)
			{
				_logger.LogDebug("UpdateRootElementBackground skipped — TheoryTheme is active.");
				return;
			}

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
					? Color.FromArgb(255, SharedThemeTokens.BackdropFallback.LightR, SharedThemeTokens.BackdropFallback.LightG, SharedThemeTokens.BackdropFallback.LightB)
					: Color.FromArgb(255, SharedThemeTokens.BackdropFallback.DarkR, SharedThemeTokens.BackdropFallback.DarkG, SharedThemeTokens.BackdropFallback.DarkB);

				rootPanel.Background = new SolidColorBrush(backgroundColor);
			}

			_logger.LogDebug(
				"Root background updated. HasActiveBackdrop: {HasActiveBackdrop}, Theme: {Theme}",
				hasActiveBackdrop, theme);
		}
		// With 
		// Changed: renamed and simplified — only sets solid fallback, never called for TheoryTheme or active backdrops
		private void SetSolidFallbackBackground(ElementTheme theme)
		{
			if (_rootElement is not Panel rootPanel)
			{
				_logger.LogWarning("Root element is not a Panel, cannot set background.");
				return;
			}

			Color backgroundColor = theme == ElementTheme.Light
				? Color.FromArgb(255, SharedThemeTokens.BackdropFallback.LightR, SharedThemeTokens.BackdropFallback.LightG, SharedThemeTokens.BackdropFallback.LightB)
				: Color.FromArgb(255, SharedThemeTokens.BackdropFallback.DarkR, SharedThemeTokens.BackdropFallback.DarkG, SharedThemeTokens.BackdropFallback.DarkB);

			rootPanel.Background = new SolidColorBrush(backgroundColor);

			_logger.LogDebug("Solid fallback background set for theme {Theme}", theme);
		}


		// Step 6 Replace - Commented out UpdateRootElementBackground(currentTheme);
		private void OnActualThemeChangedOLD(object? sender, ElementTheme theme)
		{
			// UpdateRootElementBackground(theme);
		}
		// With
		// Changed: calls SetSolidFallbackBackground, guards for modes that manage their own background
		private void OnActualThemeChanged(object? sender, ElementTheme theme)
		{
			if (_nativeThemeService.ThemeMode == ThemeMode.TheoryTheme)
			{
				return;
			}

			if (_nativeThemeService.ThemeMode == ThemeMode.Backdrop && _window?.SystemBackdrop != null)
			{
				// Active backdrop is showing — root stays transparent, nothing to update
				return;
			}

			SetSolidFallbackBackground(theme);
		}

	}
}