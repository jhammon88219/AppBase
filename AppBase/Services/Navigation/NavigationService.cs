using AppBase.Pages;
using AppBase.Services.Dialog;
using AppBase.Services.Navigation.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AppBase.Services.Navigation
{
	public interface INavigationService
	{

		/// <summary>
		/// Checks if navigation back can happen.
		/// </summary>
		bool CanNavigateBack { get;}
		/// <summary>
		/// The currently displayed Page.
		/// </summary>
		string? CurrentPageKey { get;}

		/// <summary>
		/// Init. the Nav. service with the required Frame and optional NavigationView.
		/// </summary>
		/// <param name="frame"></param>
		/// <param name="navigationView"></param>
		void Initialize(Frame frame, NavigationView? navigationView = null);
		/// <summary>
		/// Navigate to the desired Page by PageKey, with an optional nav parameter and the ability to clear the back stack.
		/// </summary>
		/// <param name="pageKey"></param>
		/// <param name="parameter"></param>
		/// <param name="clearStack"></param>
		/// <returns></returns>
		Task<bool> NavigateToAsync(string pageKey, object? parameter = null, bool clearStack = false);
		/// <summary>
		/// Navigate to the previous Page with the back button.
		/// </summary>
		/// <returns></returns>
		Task<bool> GoBackAsync();

		/// <summary>
		/// Fires when navigation to a new Page completes. Passes the new PageKey.
		/// </summary>
		event EventHandler<string>? Navigated;
	}

	public class NavigationService : INavigationService
	{
		// Private Fields
		private readonly ILogger<NavigationService> _logger;
		private readonly IDialogService _dialogService;
		private readonly IServiceProvider _serviceProvider;
		private Frame? _frame;
		private NavigationView? _navigationView;
		private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
		private readonly Dictionary<string, Type> _pageRegistry = new();
		private string? _currentPageKey;

		// Public Fields (Inerface)
		public bool CanNavigateBack => _frame?.CanGoBack ?? false;
		public string? CurrentPageKey => _currentPageKey;

		// Construtor
		public NavigationService(ILogger<NavigationService> logger, IDialogService dialogService, IServiceProvider serviceProvider)
		{
			_logger = logger;
			_dialogService = dialogService;
			_serviceProvider = serviceProvider;
		}

		// Public Members (Interface)
		public void Initialize(Frame frame, NavigationView? navigationView = null)
		{
			// Frame is required
			if (frame == null)
			{
				_logger.LogError("NavigationService.Initialize called with null frame.");
				throw new ArgumentNullException(nameof(frame));
			}

			// Store references
			_frame = frame;
			_navigationView = navigationView;  // Can be null, that's fine

			_logger.LogInformation("NavigationService initialized.");
			RegisterPages();
		}
		public async Task<bool> NavigateToAsync(string pageKey, object? parameter = null, bool clearStack = false)
		{
			// 1. Validate page exists
			if (!_pageRegistry.TryGetValue(pageKey, out Type? pageType))
			{
				_logger.LogError("Unknown page key: {PageKey}", pageKey);
				return false;
			}

			// 2. Thread safety
			await _semaphore.WaitAsync();
			try
			{
				// 3. Check navigation guard (is current page okay with leaving?)
				if (_frame?.Content is Page currentPage && currentPage.DataContext is INavigationGuard guard)
				{
					NavigationBlocker? blocker = guard.GetNavigationBlocker();
					if (blocker != null)
					{
						// Show dialog: "You have unsaved work. Leave anyway?"
						DialogResult result = await _dialogService.ShowChoiceAsync(
							blocker.Title,
							blocker.Message,
							"Stay",
							"Leave",
							"Cancel"
						);

						if (result == DialogResult.Primary) // Stay
						{
							return false;
						}
						else if (result == DialogResult.Secondary && blocker.CancelWorkAsync != null) // Leave
						{
							await blocker.CancelWorkAsync();
						}
						else if (result == DialogResult.Cancel)
						{
							return false;
						}
					}
				}

				// 4. Clear back stack if requested
				if (clearStack)
				{
					_frame?.BackStack.Clear();
				}

				// 5. Do the actual navigation (create page through DI)
				Page? newPage = _serviceProvider.GetService(pageType) as Page;
				if (newPage == null)
				{
					_logger.LogError("Could not create page: {PageKey}", pageKey);
					return false;
				}
				_frame!.Content = newPage;

				// 6. Update current page key
				_currentPageKey = pageKey;

				// 7. Call OnNavigatedToAsync if ViewModel supports it
				if (newPage.DataContext is INavigationAware aware)
				{
					await aware.OnNavigatedToAsync(new NavigationContext(parameter));
				}

				// 8. Fire Navigated event
				Navigated?.Invoke(this, pageKey);

				// 9. Log and return success
				_logger.LogInformation("Navigated to {PageKey}", pageKey);
				return true;
			}
			finally
			{
				_semaphore.Release();
			}
		}
		public async Task<bool> GoBackAsync()
		{
			// 1. Can we go back?
			if (!CanNavigateBack)
			{
				_logger.LogWarning("GoBackAsync called but cannot go back.");
				return false;
			}

			// 2. Thread safety
			await _semaphore.WaitAsync();
			try
			{
				// 3. Check navigation guard
				if (_frame?.Content is Page currentPage && currentPage.DataContext is INavigationGuard guard)
				{
					NavigationBlocker? blocker = guard.GetNavigationBlocker();
					if (blocker != null)
					{
						DialogResult result = await _dialogService.ShowChoiceAsync(
							blocker.Title,
							blocker.Message,
							"Stay",
							"Leave",
							"Cancel"
						);

						if (result == DialogResult.Primary) // Stay
						{
							return false;
						}
						else if (result == DialogResult.Secondary && blocker.CancelWorkAsync != null) // Leave
						{
							await blocker.CancelWorkAsync();
						}
						else if (result == DialogResult.Cancel)
						{
							return false;
						}
					}
				}

				// 4. Do the back navigation
				_frame?.GoBack();

				// 5. Update current page key (we need to figure out what page we're now on)
				_currentPageKey = GetPageKeyFromType(_frame?.Content?.GetType());

				// 6. Fire event, log, return
				if (_currentPageKey != null)
				{
					Navigated?.Invoke(this, _currentPageKey);
				}
				_logger.LogInformation("Navigated back to {PageKey}", _currentPageKey);
				return true;
			}
			finally
			{
				_semaphore.Release();
			}
		}

		// Helpers
		private void RegisterPages()
		{
			_pageRegistry[PageKey.Home] = typeof(HomePage);
			_pageRegistry[PageKey.Settings] = typeof(SettingsPage);
			_pageRegistry[PageKey.About] = typeof(AboutPage);
		}
		private string? GetPageKeyFromType(Type? pageType)
		{
			if (pageType == null) return null;

			foreach (var kvp in _pageRegistry)
			{
				if (kvp.Value == pageType)
				{
					return kvp.Key;
				}
			}
			return null;
		}

		// Events
		public event EventHandler<string>? Navigated;
	}
}
