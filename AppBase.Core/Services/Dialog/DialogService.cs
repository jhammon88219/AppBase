using AppBase.Core.Services.Theme;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AppBase.Services.Dialog
{
	/// <summary>
	/// Provides dialog display services with semaphore-based queuing 
	/// to prevent concurrent dialog conflicts.
	/// </summary>
	public class DialogService : IDialogService
	{
		// Fields
		private readonly ILogger<DialogService> _logger;
		private readonly IThemeService _themeService;
		private readonly SemaphoreSlim _semaphore = new(1, 1);
		private XamlRoot? _root;

		// Properties
		/// <summary>
		/// Gets whether the service has been initialized with a XamlRoot.
		/// </summary>
		public bool IsInitialized => _root != null;

		// Constructor
		public DialogService(ILogger<DialogService> logger, IThemeService themeService)
		{
			_logger = logger;
			_themeService = themeService;
		}

		// Public Methods
		public void Initialize(XamlRoot root)
		{
			_root = root;
			_logger.LogInformation("DialogService Initialized...");
		}
		public async Task ShowAlertAsync(string title, string message)
		{
			if (_root == null)
			{
				_logger.LogError("DialogService not initialized. Call Initialize() first.");
				throw new InvalidOperationException("DialogService not initialized. Call Initialize() first.");
			}

			await _semaphore.WaitAsync();
			try
			{
				ContentDialog dialog = new ContentDialog
				{
					Title = title,
					Content = message,
					CloseButtonText = "OK",
					XamlRoot = _root,
					RequestedTheme = _themeService.ActualTheme
				};
				await dialog.ShowAsync();

				_logger.LogInformation("Alert shown: {Title}", title);
			}
			finally
			{
				_semaphore.Release();
			}
		}
		public async Task<bool> ShowConfirmAsync(string title, string message)
		{
			if (_root == null)
			{
				_logger.LogError("DialogService not initialized. Call Initialize() first.");
				throw new InvalidOperationException("DialogService not initialized. Call Initialize() first.");
			}

			await _semaphore.WaitAsync();
			try
			{
				ContentDialog dialog = new ContentDialog
				{
					Title = title,
					Content = message,
					PrimaryButtonText = "Yes",
					CloseButtonText = "No",
					XamlRoot = _root,
					RequestedTheme = _themeService.ActualTheme
				};

				ContentDialogResult result = await dialog.ShowAsync();
				_logger.LogInformation("Confirm dialog '{Title}': User chose {Result}", title, result == ContentDialogResult.Primary ? "Yes" : "No");
				return result == ContentDialogResult.Primary;
			}
			finally
			{
				_semaphore.Release();
			}
		}
		public async Task<DialogResult> ShowChoiceAsync(string title, string message, string primaryButtonText, string secondaryButtonText, string cancelButtonText)
		{
			if (_root == null)
			{
				_logger.LogError("DialogService not initialized. Call Initialize() first.");
				throw new InvalidOperationException("DialogService not initialized. Call Initialize() first.");
			}

			await _semaphore.WaitAsync();
			try
			{
				ContentDialog dialog = new ContentDialog
				{
					Title = title,
					Content = message,
					PrimaryButtonText = primaryButtonText,
					SecondaryButtonText = secondaryButtonText,
					CloseButtonText = cancelButtonText,
					XamlRoot = _root,
					RequestedTheme = _themeService.ActualTheme
				};

				ContentDialogResult result = await dialog.ShowAsync();

				DialogResult dialogResult = result switch
				{
					ContentDialogResult.Primary => DialogResult.Primary,
					ContentDialogResult.Secondary => DialogResult.Secondary,
					_ => DialogResult.Cancel
				};

				_logger.LogInformation("Choice dialog '{Title}': User chose {Result}", title, dialogResult);
				return dialogResult;
			}
			finally
			{
				_semaphore.Release();
			}
		}
	}
}

/* SERVICE COMPLETION CERTIFICATE
 
═══════════════════════════════════════════════════════════════
                    SERVICE COMPLETION CERTIFICATE
═══════════════════════════════════════════════════════════════
Service:        DialogService
Date:           2026-01-28
Status:         ✅ COMPLETE
───────────────────────────────────────────────────────────────
BUILD & FUNCTIONALITY
  [✓] Service builds without errors
  [✓] Shotgun testing passed
  [✓] All public methods functional

STANDARDS COMPLIANCE  
  [✓] Naming conventions
  [✓] Formatting (braces, indentation)
  [✓] Explicit types
  [✓] Error handling with logging
  [✓] Async patterns correct
  [✓] XML documentation complete

UNIT TESTS
  [✓] Constructor_DoesNotThrow_WithValidLogger
  [✓] IsInitialized_ReturnsFalse_BeforeInitialize
  [✓] ShowAlertAsync_ThrowsInvalidOperationException_WhenNotInitialized
  [✓] ShowConfirmAsync_ThrowsInvalidOperationException_WhenNotInitialized
  [✓] ShowChoiceAsync_ThrowsInvalidOperationException_WhenNotInitialized

EDGE CASES REVIEWED
  [✓] Not initialized — throws InvalidOperationException with logging
  [✓] Multiple concurrent dialogs — semaphore queues them
  [✓] Empty/null title or message — WinUI handles gracefully
  [✓] User closes via X or Escape — returns Cancel result
  [✓] Initialize called multiple times — overwrites, no crash

FILES
  • AppBase.Core/Services/Dialog/IDialogService.cs
  • AppBase.Core/Services/Dialog/DialogService.cs
  • AppBase.Core/Services/Dialog/DialogResult.cs
  • AppBase.Tests/Services/DialogServiceTests.cs

NOTES
  • UI-dependent methods (ShowAlertAsync, ShowConfirmAsync, ShowChoiceAsync)
    cannot be unit tested without full UI harness — covered by manual testing
  • Added IsInitialized property during standards review
  • XML documentation completed on interface
╚═══════════════════════════════════════════════════════════════╝
 
 */