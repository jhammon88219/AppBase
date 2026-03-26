using AppBase.Constants;
using AppBase.Core.Services.Navigation;
using AppBase.Services.Dialog;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AppBase.Services.Navigation
{
	/// <summary>
	/// Provides page navigation services with custom back stack management,
	/// navigation guards, and NavigationView synchronization.
	/// </summary>
	public class NavigationService : INavigationService
	{
		// Private Fields
		private readonly ILogger<NavigationService> _logger;
		private readonly IDialogService _dialogService;
		private readonly IServiceProvider _serviceProvider;
		private readonly SemaphoreSlim _semaphore = new(1, 1);
		private readonly Dictionary<string, Type> _pageRegistry = new();
		private readonly Stack<string> _backStack = new();
		private Frame? _frame;
		private NavigationView? _navigationView;
		private string? _currentPageKey;

		// Public Properties
		/// <summary>
		/// Checks if navigation back can happen.
		/// </summary>
		public bool CanNavigateBack => _backStack.Count > 0;
		/// <summary>
		/// The currently displayed page key.
		/// </summary>
		public string? CurrentPageKey => _currentPageKey;
		/// <summary>
		/// Gets whether the service has been initialized with a Frame.
		/// </summary>
		public bool IsInitialized => _frame != null;

		// Constructor
		public NavigationService(ILogger<NavigationService> logger, IDialogService dialogService, IServiceProvider serviceProvider)
		{
			_logger = logger;
			_dialogService = dialogService;
			_serviceProvider = serviceProvider;
		}

		// Public Methods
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
		}


		//public async Task<bool> NavigateToAsync(string pageKey, object? parameter = null, bool clearStack = false)
		//{
		//	// 1. Validate page exists
		//	if (!_pageRegistry.TryGetValue(pageKey, out Type? pageType))
		//	{
		//		_logger.LogError("Unknown page key: {PageKey}", pageKey);
		//		return false;
		//	}

		//	if (_frame == null)
		//	{
		//		_logger.LogError("NavigationService not initialized. Call Initialize() first.");
		//		throw new InvalidOperationException("NavigationService not initialized. Call Initialize() first.");
		//	}

		//	// 2. Skip if already on this page
		//	if (_currentPageKey == pageKey)
		//	{
		//		_logger.LogDebug("Already on {PageKey}, skipping navigation.", pageKey);
		//		return true;  // Return true because we're "successfully" on the requested page
		//	}

		//	// 3. Thread safety
		//	await _semaphore.WaitAsync();
		//	try
		//	{
		//		// 4. Check navigation guard (is current page okay with leaving?)
		//		if (_frame?.Content is Page currentPage && currentPage.DataContext is INavigationGuard guard)
		//		{
		//			NavigationBlocker? blocker = guard.GetNavigationBlocker();
		//			if (blocker != null)
		//			{
		//				// Show dialog: "You have unsaved work. Leave anyway?"
		//				DialogResult result = await _dialogService.ShowChoiceAsync(
		//					blocker.Title,
		//					blocker.Message,
		//					"Stay",
		//					"Leave",
		//					"Cancel"
		//				);

		//				if (result == DialogResult.Primary) // Stay
		//				{
		//					return false;
		//				}
		//				else if (result == DialogResult.Secondary && blocker.CancelWorkAsync != null) // Leave
		//				{
		//					await blocker.CancelWorkAsync();
		//				}
		//				else if (result == DialogResult.Cancel)
		//				{
		//					return false;
		//				}
		//			}
		//		}

		//		// 5. Clear back stack if requested
		//		if (clearStack)
		//		{
		//			_backStack.Clear();  // Clear OUR stack, not the Frame's
		//		}

		//		// 6. Do the actual navigation (create page through DI)
		//		Page? newPage = _serviceProvider.GetService(pageType) as Page;
		//		if (newPage == null)
		//		{
		//			_logger.LogError("Could not create page: {PageKey}", pageKey);
		//			return false;
		//		}

		//		// Push current page onto back stack before navigating away
		//		//if (_currentPageKey != null)
		//		//{
		//		//	_backStack.Push(_currentPageKey);
		//		//}
		//		// Notify current page it's leaving — allows cleanup before content is swapped
		//		// (e.g. collapsing SettingsExpander to prevent visual bleed-through on transition)
		//		if (_frame?.Content is Page leavingPage && leavingPage.DataContext is INavigationLeaving leaving)
		//		{
		//			leaving.OnNavigatingAway();
		//		}

		//		// Push current page onto back stack before navigating away
		//		if (_currentPageKey != null)
		//		{
		//			_backStack.Push(_currentPageKey);
		//		}

		//		_frame!.Content = newPage;





		//		_frame!.Content = newPage;

		//		// 7. Update current page key
		//		_currentPageKey = pageKey;

		//		// 8. Call OnNavigatedToAsync if ViewModel supports it
		//		if (newPage.DataContext is INavigationAware aware)
		//		{
		//			await aware.OnNavigatedToAsync(new NavigationContext(parameter));
		//		}

		//		// 9. Fire Navigated event
		//		Navigated?.Invoke(this, pageKey);

		//		// 10. Log and return success
		//		_logger.LogInformation("Navigated to {PageKey}", pageKey);
		//		UpdateBackButtonState();
		//		UpdateSelectedNavigationItem();
		//		return true;
		//	}
		//	finally
		//	{
		//		_semaphore.Release();
		//	}
		//}
		public async Task<bool> NavigateToAsync(string pageKey, object? parameter = null, bool clearStack = false)
		{
			// 1. Validate page exists
			if (!_pageRegistry.TryGetValue(pageKey, out Type? pageType))
			{
				_logger.LogError("Unknown page key: {PageKey}", pageKey);
				return false;
			}

			if (_frame == null)
			{
				_logger.LogError("NavigationService not initialized. Call Initialize() first.");
				throw new InvalidOperationException("NavigationService not initialized. Call Initialize() first.");
			}

			// 2. Skip if already on this page
			if (_currentPageKey == pageKey)
			{
				_logger.LogDebug("Already on {PageKey}, skipping navigation.", pageKey);
				return true;
			}

			// 3. Thread safety
			await _semaphore.WaitAsync();
			try
			{
				// 4. Check navigation guard (is current page okay with leaving?)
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

				// 5. Clear back stack if requested
				if (clearStack)
				{
					_backStack.Clear();
				}

				// 6. Notify current page it is leaving — allows visual cleanup before content
				//    is swapped (e.g. collapsing SettingsExpander to prevent bleed-through)
				if (_frame?.Content is Page leavingPage && leavingPage.DataContext is INavigationLeaving leaving)
				{
					leaving.OnNavigatingAway();
				}

				// 7. Do the actual navigation (create page through DI)
				Page? newPage = _serviceProvider.GetService(pageType) as Page;
				if (newPage == null)
				{
					_logger.LogError("Could not create page: {PageKey}", pageKey);
					return false;
				}

				// Push current page onto back stack before navigating away
				if (_currentPageKey != null)
				{
					_backStack.Push(_currentPageKey);
				}

				_frame!.Content = newPage;

				// 8. Update current page key
				_currentPageKey = pageKey;

				// 9. Call OnNavigatedToAsync if ViewModel supports it
				if (newPage.DataContext is INavigationAware aware)
				{
					await aware.OnNavigatedToAsync(new NavigationContext(parameter));
				}

				// 10. Fire Navigated event
				Navigated?.Invoke(this, pageKey);

				// 11. Log and return success
				_logger.LogInformation("Navigated to {PageKey}", pageKey);
				UpdateBackButtonState();
				UpdateSelectedNavigationItem();
				return true;
			}
			finally
			{
				_semaphore.Release();
			}
		}









		//public async Task<bool> GoBackAsync()
		//{


		//	// 1. Can we go back? Check our stack, not the Frame's.
		//	if (!CanNavigateBack)
		//	{
		//		_logger.LogWarning("GoBackAsync called but cannot go back.");
		//		return false;
		//	}

		//	if (_frame == null)
		//	{
		//		_logger.LogError("NavigationService not initialized. Call Initialize() first.");
		//		throw new InvalidOperationException("NavigationService not initialized. Call Initialize() first.");
		//	}

		//	// 2. Thread safety - only one navigation at a time
		//	await _semaphore.WaitAsync();
		//	try
		//	{
		//		// 3. Check navigation guard on current page (same as forward navigation)
		//		if (_frame?.Content is Page currentPage && currentPage.DataContext is INavigationGuard guard)
		//		{
		//			NavigationBlocker? blocker = guard.GetNavigationBlocker();
		//			if (blocker != null)
		//			{
		//				DialogResult result = await _dialogService.ShowChoiceAsync(
		//					blocker.Title,
		//					blocker.Message,
		//					"Stay",
		//					"Leave",
		//					"Cancel"
		//				);

		//				if (result == DialogResult.Primary)
		//				{
		//					return false;
		//				}
		//				else if (result == DialogResult.Secondary && blocker.CancelWorkAsync != null)
		//				{
		//					await blocker.CancelWorkAsync();
		//				}
		//				else if (result == DialogResult.Cancel)
		//				{
		//					return false;
		//				}
		//			}
		//		}

		//		// 4. Pop the previous page key from our stack
		//		string previousPageKey = _backStack.Pop();

		//		// 5. Look up the page type in our registry
		//		if (!_pageRegistry.TryGetValue(previousPageKey, out Type? pageType))
		//		{
		//			_logger.LogError("Back stack contained unknown page key: {PageKey}", previousPageKey);
		//			return false;
		//		}

		//		// 6. Create the page through DI (same as forward navigation)
		//		Page? newPage = _serviceProvider.GetService(pageType) as Page;
		//		if (newPage == null)
		//		{
		//			_logger.LogError("Could not create page for back navigation: {PageKey}", previousPageKey);
		//			return false;
		//		}

		//		// 7. Set the frame content — NOTE: we do NOT push to back stack here!
		//		_frame!.Content = newPage;

		//		// 8. Update current page key
		//		_currentPageKey = previousPageKey;

		//		// 9. Call OnNavigatedToAsync if the ViewModel supports it
		//		if (newPage.DataContext is INavigationAware aware)
		//		{
		//			await aware.OnNavigatedToAsync(new NavigationContext());
		//		}

		//		// 10. Fire Navigated event and log
		//		Navigated?.Invoke(this, previousPageKey);
		//		_logger.LogInformation("Navigated back to {PageKey}", previousPageKey);
		//		UpdateBackButtonState();
		//		UpdateSelectedNavigationItem();
		//		return true;
		//	}
		//	finally
		//	{
		//		_semaphore.Release();
		//	}
		//}
		public async Task<bool> GoBackAsync()
		{
			// 1. Can we go back? Check our stack, not the Frame's.
			if (!CanNavigateBack)
			{
				_logger.LogWarning("GoBackAsync called but cannot go back.");
				return false;
			}

			if (_frame == null)
			{
				_logger.LogError("NavigationService not initialized. Call Initialize() first.");
				throw new InvalidOperationException("NavigationService not initialized. Call Initialize() first.");
			}

			// 2. Thread safety - only one navigation at a time
			await _semaphore.WaitAsync();
			try
			{
				// 3. Check navigation guard on current page (same as forward navigation)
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

						if (result == DialogResult.Primary)
						{
							return false;
						}
						else if (result == DialogResult.Secondary && blocker.CancelWorkAsync != null)
						{
							await blocker.CancelWorkAsync();
						}
						else if (result == DialogResult.Cancel)
						{
							return false;
						}
					}
				}

				// 4. Pop the previous page key from our stack
				string previousPageKey = _backStack.Pop();

				// 5. Look up the page type in our registry
				if (!_pageRegistry.TryGetValue(previousPageKey, out Type? pageType))
				{
					_logger.LogError("Back stack contained unknown page key: {PageKey}", previousPageKey);
					return false;
				}

				// 6. Create the page through DI (same as forward navigation)
				Page? newPage = _serviceProvider.GetService(pageType) as Page;
				if (newPage == null)
				{
					_logger.LogError("Could not create page for back navigation: {PageKey}", previousPageKey);
					return false;
				}

				// 7. Notify current page it is leaving
				if (_frame?.Content is Page leavingPage && leavingPage.DataContext is INavigationLeaving leaving)
				{
					leaving.OnNavigatingAway();
				}

				// 8. Set the frame content — NOTE: we do NOT push to back stack here!
				_frame!.Content = newPage;

				// 9. Update current page key
				_currentPageKey = previousPageKey;

				// 10. Call OnNavigatedToAsync if the ViewModel supports it
				if (newPage.DataContext is INavigationAware aware)
				{
					await aware.OnNavigatedToAsync(new NavigationContext());
				}

				// 11. Fire Navigated event and log
				Navigated?.Invoke(this, previousPageKey);
				_logger.LogInformation("Navigated back to {PageKey}", previousPageKey);
				UpdateBackButtonState();
				UpdateSelectedNavigationItem();
				return true;
			}
			finally
			{
				_semaphore.Release();
			}
		}














		public void RegisterPage(string pageKey, Type pageType)
		{
			if (_pageRegistry.ContainsKey(pageKey))
			{
				_logger.LogError("Page key '{PageKey}' is already registered.", pageKey);
				throw new InvalidOperationException($"Page key '{pageKey}' is already registered.");
			}

			_pageRegistry[pageKey] = pageType;
			_logger.LogDebug("Registered page: {PageKey} -> {PageType}", pageKey, pageType.Name);
		}
		public void SyncNavigationViewSelection()
		{
			UpdateSelectedNavigationItem();
		}

		// Helpers
		private void UpdateBackButtonState()
		{
			if (_navigationView != null)
			{
				_navigationView.IsBackEnabled = CanNavigateBack;
			}
		}
		private void UpdateSelectedNavigationItem()
		{
			if (_navigationView == null || _currentPageKey == null) return;

			// Handle Settings specially — it's not in MenuItems
			if (_currentPageKey == PageKeys.Settings)
			{
				_navigationView.SelectedItem = _navigationView.SettingsItem;
				return;
			}

			foreach (object menuItem in _navigationView.MenuItems)
			{
				if (menuItem is NavigationViewItem navItem && navItem.Tag is string tag && tag == _currentPageKey)
				{
					_navigationView.SelectedItem = navItem;
					return;
				}
			}
		}

		// Events
		public event EventHandler<string>? Navigated;
	}
}