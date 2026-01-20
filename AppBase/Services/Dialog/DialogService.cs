using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AppBase.Services.Dialog
{
	public interface IDialogService
	{
		/// <summary>
		/// Initialize the dialog service with the required XamlRoot object.
		/// </summary>
		/// <param name="root"></param>
		void Initialize(XamlRoot root);
		/// <summary>
		/// Show a simple dialog with information and an 'OK' button.
		/// </summary>
		/// <param name="title"></param>
		/// <param name="message"></param>
		/// <returns></returns>
		Task ShowAlertAsync(string title, string message);
		/// <summary>
		/// Show a confirmation/yes or no dialog.
		/// </summary>
		/// <param name="title"></param>
		/// <param name="message"></param>
		/// <returns></returns>
		Task<bool> ShowConfirmAsync(string title, string message);
		/// <summary>
		/// Show a dialog with dialog with 3 choices with settable button text.
		/// </summary>
		/// <param name="title"></param>
		/// <param name="message"></param>
		/// <param name="primaryButtonText"></param>
		/// <param name="secondaryButtonText"></param>
		/// <param name="cancelButtonText"></param>
		/// <returns></returns>
		Task<DialogResult> ShowChoiceAsync(string title, string message, string primaryButtonText, string secondaryButtonText, string cancelButtonText);
	}

	public class DialogService : IDialogService
	{
		// Fields
		private readonly ILogger<DialogService> _logger;
		private XamlRoot? _root;
		private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

		// Constructor
		public DialogService(ILogger<DialogService> logger)
		{
			_logger = logger;
		}

		// Public Members (Interface)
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

			await _semaphore.WaitAsync();  // Wait your turn
			try
			{
				// Do the actual work here
				var dialog = new ContentDialog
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
				_semaphore.Release();  // Let the next one in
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
				var dialog = new ContentDialog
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
				var dialog = new ContentDialog
				{
					Title = title,
					Content = message,
					PrimaryButtonText = primaryButtonText,
					SecondaryButtonText = secondaryButtonText,
					CloseButtonText = cancelButtonText,
					XamlRoot = _root
				};

				ContentDialogResult result = await dialog.ShowAsync();

				// Convert WinUI's ContentDialogResult to our DialogResult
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
