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
		private readonly SemaphoreSlim _semaphore = new(1, 1);
		private XamlRoot? _root;

		// Properties
		/// <summary>
		/// Gets whether the service has been initialized with a XamlRoot.
		/// </summary>
		public bool IsInitialized => _root != null;

		// Constructor
		public DialogService(ILogger<DialogService> logger)
		{
			_logger = logger;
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
					XamlRoot = _root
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
					XamlRoot = _root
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
					XamlRoot = _root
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