using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace AppBase.Services.Navigation
{
	//public interface INavigationService
	//{
	//	/// <summary>
	//	/// Gets the list of main menu navigation items (discovered from [NavigationPage] attributes).
	//	/// </summary>
	//	IReadOnlyList<NavigationItem> MainNavigationItems { get; }
	//	/// <summary>
	//	/// Gets the list of footer navigation items (discovered from [NavigationPage] attributes).
	//	/// </summary>
	//	IReadOnlyList<NavigationItem> FooterNavigationItems { get; }
	//	/// <summary>
	//	/// Gets a value indicating whether backward navigation is possible.
	//	/// </summary>
	//	bool CanGoBack { get; }
	//	/// <summary>
	//	/// Initializes the navigation service with the Frame and NavigationView controls.
	//	/// Call this once from ShellPage after controls are loaded.
	//	/// </summary>
	//	void Initialize(Frame frame, NavigationView navigationView);
	//	/// <summary>
	//	/// Navigates to the page registered with the specified key.
	//	/// </summary>
	//	/// <param name="pageKey">The unique key from [NavigationPage(Key = "...")]</param>
	//	/// <param name="parameter">Optional parameter to pass to the target page.</param>
	//	/// <returns>True if navigation succeeded; otherwise, false.</returns>
	//	bool NavigateTo(string pageKey, object? parameter = null);
	//	/// <summary>
	//	/// Navigates backward in the navigation stack.
	//	/// </summary>
	//	/// <returns>True if navigation succeeded; otherwise, false.</returns>
	//	bool GoBack();
	//	/// <summary>
	//	/// Raised after navigation occurs (forward or back).
	//	/// </summary>
	//	event EventHandler? Navigated;
	//}

	//public sealed class NavigationService : INavigationService
	//{
	//	/* Dependencies */
	//	private readonly IServiceProvider _serviceProvider;
	//	private readonly ILogger<NavigationService> _logger;

	//	/* Page Registry */
	//	private readonly Dictionary<string, Type> _pageRegistry = new();
	//	private readonly Dictionary<string, NavigationItem> _navigationItemRegistry = new();
	//	private readonly List<NavigationItem> _mainNavigationItems = [];
	//	private readonly List<NavigationItem> _footerNavigationItems = [];

	//	/* Navigation State */
	//	private readonly Stack<string> _backStack = new();
	//	private string? _currentPageKey;
	//	private Frame? _frame;
	//	private NavigationView? _navigationView;

	//	/* Events */
	//	public event EventHandler? Navigated;

	//	/* Ctor */
	//	public NavigationService(IServiceProvider serviceProvider,
	//							 ILogger<NavigationService> logger)
	//	{
	//		_serviceProvider = serviceProvider;
	//		_logger = logger;

	//		DiscoverNavigationPages();
	//	}

	//	/* Properties */
	//	public IReadOnlyList<NavigationItem> MainNavigationItems => _mainNavigationItems;
	//	public IReadOnlyList<NavigationItem> FooterNavigationItems => _footerNavigationItems;
	//	public bool CanGoBack => _backStack.Count > 0;

	//	/* Public Methods */
	//	public void Initialize(Frame frame, NavigationView navigationView)
	//	{
	//		_frame = frame;                   // Wire up the Frame in the Shell Page.
	//		_navigationView = navigationView; // Wire up the NavigationView in the Shell Page.

	//		PopulateNavigationView(); // Add all discovered pages as NavigationViewItems to the nav panel.

	//		_logger.LogInformation("NavigationService initialized."); // LOG: Successful Init.
	//	}
	//	public bool NavigateTo(string pageKey, object? parameter = null)
	//	{
	//		var pageType = _pageRegistry.GetValueOrDefault(pageKey); // Get the PageType from the passed in PageKey.

	//		// Fail if the Page requested doesnt exist.
	//		if (pageType is null)
	//		{
	//			_logger.LogError("Navigation failed: No page registered with key '{PageKey}'.", pageKey);                     // LOG: Nav failed for bad Page.
	//			throw new ArgumentException($"Navigation failed: No page registered with key '{pageKey}'.", nameof(pageKey)); // THROW
	//		}
	//		// Fail for a null Frame.
	//		if (_frame is null)
	//		{
	//			_logger.LogError("Navigation failed: NavigationService has not been initialized. Call Initialize() first.");                    // LOG: Nav failed for null frame.
	//			throw new InvalidOperationException("Navigation failed: NavigationService has not been initialized. Call Initialize() first."); // THROW
	//		}
	//		// Skip nav if the Page requested is the current Page.
	//		if (_frame.Content?.GetType() == pageType)
	//		{
	//			_logger.LogDebug("Navigation skipped: Already on page '{PageKey}'.", pageKey); // LOG: Log the nav skip.
	//			return false;
	//		}
	//		// If there is a current Page...
	//		if (_currentPageKey is not null)
	//		{
	//			_backStack.Push(_currentPageKey);                                                                              // Add the current Page to the Back stack.
	//			_logger.LogDebug("Pushed '{PageKey}' to back stack. Stack depth: {Depth}", _currentPageKey, _backStack.Count); // LOG: Log the Back stack push.
	//		}

	//		var page = _serviceProvider.GetRequiredService(pageType); // Resolve the Page instance from DI (with its dependencies injected).
	//		_frame.Content = page;                                    // Assign the requested Page to the Content of the Frame.
	//		_currentPageKey = pageKey;                                // Track where we are now (for back stack on next navigation).

	//		_logger.LogInformation("Navigated to '{PageKey}'.", pageKey); // LOG: Log the navigation.
	//		UpdateSelectedItem(pageKey);                                  // Update/Sync the selected NavigationView Item to reflect the Page we navigated to.
	//		Navigated?.Invoke(this, EventArgs.Empty);                     // Raise the Navigated event so listeners (like the ViewModel) can react.

	//		return true; // Successful Navigation.

	//		// TODO: object? parameter = null....Not using the parameter atm.
	//	}
	//	public bool GoBack()
	//	{
	//		// Fail for a null Frame.
	//		if (_frame is null)
	//		{
	//			_logger.LogError("GoBack failed: NavigationService has not been initialized. Call Initialize() first.");                    // LOG: Nav failure.
	//			throw new InvalidOperationException("GoBack failed: NavigationService has not been initialized. Call Initialize() first."); // THROW
	//		}
	//		// Skip back nav if back stack is empty.
	//		if (_backStack.Count == 0)
	//		{
	//			_logger.LogDebug("GoBack skipped: No back stack available."); // LOG: Empty Back Stack.
	//			return false;
	//		}

	//		var previousPageKey = _backStack.Pop();                   // Get the previous PageKey from the back stack.
	//		var pageType = _pageRegistry[previousPageKey];            // Get the PageType from the PageKey.
	//		var page = _serviceProvider.GetRequiredService(pageType); // Resolve the Page instance from DI (with its dependencies injected).
	//		_frame.Content = page;                                    // Assign the Page to the Content of the Frame.
	//		_currentPageKey = previousPageKey;                        // Track the current Page.

	//		_logger.LogInformation("Navigated back to '{PageKey}'. Stack depth: {Depth}", previousPageKey, _backStack.Count); // LOG: Log the back navigation.
	//		UpdateSelectedItem(previousPageKey);                                                                              // Update/Sync the selected NavigationView Item.
	//		Navigated?.Invoke(this, EventArgs.Empty);                                                                         // Raise the Navigated event. 

	//		return true;
	//	}

	//	/* Private Methods */
	//	private void DiscoverNavigationPages()
	//	{
	//		var assembly = Assembly.GetExecutingAssembly();
	//		var pagesWithAttribute = assembly.GetTypes()
	//			.Where(t => t.GetCustomAttribute<NavigationPageAttribute>() is not null)
	//			.Select(t => (Type: t, Attribute: t.GetCustomAttribute<NavigationPageAttribute>()!))
	//			.ToList();

	//		foreach (var (pageType, attribute) in pagesWithAttribute)
	//		{
	//			if (_pageRegistry.ContainsKey(attribute.Key))
	//			{
	//				_logger.LogError("Duplicate navigation key '{Key}' found on type '{Type}'.", attribute.Key, pageType.FullName);
	//				throw new InvalidOperationException($"Duplicate navigation key '{attribute.Key}' found on type '{pageType.FullName}'.");
	//			}

	//			_pageRegistry[attribute.Key] = pageType;

	//			var navigationItem = new NavigationItem
	//			{
	//				Key = attribute.Key,
	//				DisplayName = attribute.DisplayName,
	//				Icon = attribute.Icon,
	//				Order = attribute.Order,
	//				IsFooter = attribute.IsFooter
	//			};

	//			_navigationItemRegistry[attribute.Key] = navigationItem;

	//			if (attribute.IsFooter)
	//			{
	//				_footerNavigationItems.Add(navigationItem);
	//			}
	//			else
	//			{
	//				_mainNavigationItems.Add(navigationItem);
	//			}

	//			_logger.LogDebug("Discovered navigation page: {Key} -> {Type}", attribute.Key, pageType.FullName);
	//		}

	//		_mainNavigationItems.Sort((a, b) => a.Order.CompareTo(b.Order));
	//		_footerNavigationItems.Sort((a, b) => a.Order.CompareTo(b.Order));

	//		_logger.LogInformation(
	//			"Page discovery complete. Found {MainCount} main items and {FooterCount} footer items.",
	//			_mainNavigationItems.Count,
	//			_footerNavigationItems.Count);
	//	}
	//	private void PopulateNavigationView()
	//	{
	//		if (_navigationView is null)
	//		{
	//			return;
	//		}

	//		_navigationView.MenuItems.Clear();
	//		foreach (var item in _mainNavigationItems)
	//		{
	//			_navigationView.MenuItems.Add(CreateNavigationViewItem(item));
	//		}

	//		_navigationView.FooterMenuItems.Clear();
	//		foreach (var item in _footerNavigationItems)
	//		{
	//			_navigationView.FooterMenuItems.Add(CreateNavigationViewItem(item));
	//		}
	//	}
	//	private static NavigationViewItem CreateNavigationViewItem(NavigationItem item)
	//	{
	//		return new NavigationViewItem
	//		{
	//			Content = item.DisplayName,
	//			Icon = new SymbolIcon(item.Icon),
	//			Tag = item.Key
	//		};
	//	}
	//	private void UpdateSelectedItem(string pageKey)
	//	{
	//		if (_navigationView is null)
	//		{
	//			return;
	//		}

	//		var allItems = _navigationView.MenuItems
	//			.Concat(_navigationView.FooterMenuItems)
	//			.OfType<NavigationViewItem>();

	//		var targetItem = allItems.FirstOrDefault(i => i.Tag as string == pageKey);

	//		if (targetItem is not null)
	//		{
	//			_navigationView.SelectedItem = targetItem;
	//		}
	//	}
	//}

	public interface INavigationService
	{
		/// <summary>
		/// Gets the list of main menu navigation items (discovered from [NavigationPage] attributes).
		/// </summary>
		IReadOnlyList<NavigationItem> MainNavigationItems { get; }
		/// <summary>
		/// Gets the list of footer navigation items (discovered from [NavigationPage] attributes).
		/// </summary>
		IReadOnlyList<NavigationItem> FooterNavigationItems { get; }
		/// <summary>
		/// Gets a value indicating whether backward navigation is possible.
		/// </summary>
		bool CanGoBack { get; }
		/// <summary>
		/// Initializes the navigation service with the Frame and NavigationView controls.
		/// Call this once from ShellPage after controls are loaded.
		/// </summary>
		void Initialize(Frame frame, NavigationView navigationView);
		/// <summary>
		/// Navigates to the page registered with the specified key.
		/// </summary>
		/// <param name="pageKey">The unique key from [NavigationPage(Key = "...")]</param>
		/// <param name="parameter">Optional parameter to pass to the target page.</param>
		/// <returns>True if navigation succeeded; otherwise, false.</returns>
		bool NavigateTo(string pageKey, object? parameter = null);
		/// <summary>
		/// Navigates backward in the navigation stack.
		/// </summary>
		/// <returns>True if navigation succeeded; otherwise, false.</returns>
		bool GoBack();
		/// <summary>
		/// Raised after navigation occurs (forward or back).
		/// </summary>
		event EventHandler? Navigated;
	}

	public sealed class NavigationService : INavigationService
	{
		/* Dependencies */
		private readonly IServiceProvider _serviceProvider;
		private readonly ILogger<NavigationService> _logger;

		/* Page Registry - Maps page keys to their types and metadata */
		private readonly Dictionary<string, Type> _pageRegistry = new();
		private readonly Dictionary<string, NavigationItem> _navigationItemRegistry = new();
		private readonly List<NavigationItem> _mainNavigationItems = [];
		private readonly List<NavigationItem> _footerNavigationItems = [];

		/* Page Cache - Maps page keys to actual page instances for reuse */
		private readonly Dictionary<string, Page> _pageCache = new();

		/* Navigation State */
		private readonly Stack<string> _backStack = new();
		private string? _currentPageKey;
		private Frame? _frame;
		private NavigationView? _navigationView;

		/* Events */
		public event EventHandler? Navigated;

		/* Ctor */
		public NavigationService(IServiceProvider serviceProvider,
								 ILogger<NavigationService> logger)
		{
			_serviceProvider = serviceProvider;
			_logger = logger;

			DiscoverNavigationPages();
		}

		/* Properties */
		public IReadOnlyList<NavigationItem> MainNavigationItems => _mainNavigationItems;
		public IReadOnlyList<NavigationItem> FooterNavigationItems => _footerNavigationItems;
		public bool CanGoBack => _backStack.Count > 0;

		/* Public Methods */
		public void Initialize(Frame frame, NavigationView navigationView)
		{
			_frame = frame;
			_navigationView = navigationView;

			PopulateNavigationView();

			_logger.LogInformation("NavigationService initialized.");
		}
		public bool NavigateTo(string pageKey, object? parameter = null)
		{
			var pageType = _pageRegistry.GetValueOrDefault(pageKey);

			// Fail if the Page requested doesn't exist
			if (pageType is null)
			{
				_logger.LogError("Navigation failed: No page registered with key '{PageKey}'.", pageKey);
				throw new ArgumentException($"Navigation failed: No page registered with key '{pageKey}'.", nameof(pageKey));
			}

			// Fail for a null Frame
			if (_frame is null)
			{
				_logger.LogError("Navigation failed: NavigationService has not been initialized. Call Initialize() first.");
				throw new InvalidOperationException("Navigation failed: NavigationService has not been initialized. Call Initialize() first.");
			}

			// Skip nav if the Page requested is the current Page
			if (_frame.Content?.GetType() == pageType && _currentPageKey == pageKey)
			{
				_logger.LogDebug("Navigation skipped: Already on page '{PageKey}'.", pageKey);
				return false;
			}

			// Push current page to back stack before navigating away
			if (_currentPageKey is not null)
			{
				_backStack.Push(_currentPageKey);
				_logger.LogDebug("Pushed '{PageKey}' to back stack. Stack depth: {Depth}", _currentPageKey, _backStack.Count);
			}

			// Get or create the page instance based on cache mode
			var navigationItem = _navigationItemRegistry[pageKey];
			var page = GetOrCreatePage(pageKey, pageType, navigationItem.CacheMode);

			Debug.WriteLine($"[NavigationService] About to call ResetNavigationProperties for {pageKey}");

			// Reset any properties marked with [ResetOnNavigate] in the page's ViewModel
			ResetNavigationProperties(page);

			Debug.WriteLine($"[NavigationService] Finished ResetNavigationProperties for {pageKey}");

			// Set the page as the Frame's content
			_frame.Content = page;
			_currentPageKey = pageKey;

			_logger.LogInformation("Navigated to '{PageKey}' (cached: {IsCached}).", pageKey, navigationItem.CacheMode == PageCacheMode.Enabled);
			UpdateSelectedItem(pageKey);
			Navigated?.Invoke(this, EventArgs.Empty);

			return true;
		}
		public bool GoBack()
		{
			// Fail for a null Frame
			if (_frame is null)
			{
				_logger.LogError("GoBack failed: NavigationService has not been initialized. Call Initialize() first.");
				throw new InvalidOperationException("GoBack failed: NavigationService has not been initialized. Call Initialize() first.");
			}

			// Skip back nav if back stack is empty
			if (_backStack.Count == 0)
			{
				_logger.LogDebug("GoBack skipped: No back stack available.");
				return false;
			}

			var previousPageKey = _backStack.Pop();
			var pageType = _pageRegistry[previousPageKey];
			var navigationItem = _navigationItemRegistry[previousPageKey];

			// Get or create the page instance based on cache mode
			var page = GetOrCreatePage(previousPageKey, pageType, navigationItem.CacheMode);

			// Reset any properties marked with [ResetOnNavigate] in the page's ViewModel
			ResetNavigationProperties(page);

			_frame.Content = page;
			_currentPageKey = previousPageKey;

			_logger.LogInformation("Navigated back to '{PageKey}'. Stack depth: {Depth}", previousPageKey, _backStack.Count);
			UpdateSelectedItem(previousPageKey);
			Navigated?.Invoke(this, EventArgs.Empty);

			return true;
		}

		/* Private Methods */
		private void DiscoverNavigationPages()
		{
			var assembly = Assembly.GetExecutingAssembly();
			var pagesWithAttribute = assembly.GetTypes()
				.Where(t => t.GetCustomAttribute<NavigationPageAttribute>() is not null)
				.Select(t => (Type: t, Attribute: t.GetCustomAttribute<NavigationPageAttribute>()!))
				.ToList();

			foreach (var (pageType, attribute) in pagesWithAttribute)
			{
				if (_pageRegistry.ContainsKey(attribute.Key))
				{
					_logger.LogError("Duplicate navigation key '{Key}' found on type '{Type}'.", attribute.Key, pageType.FullName);
					throw new InvalidOperationException($"Duplicate navigation key '{attribute.Key}' found on type '{pageType.FullName}'.");
				}

				_pageRegistry[attribute.Key] = pageType;

				var navigationItem = new NavigationItem
				{
					Key = attribute.Key,
					DisplayName = attribute.DisplayName,
					Icon = attribute.Icon,
					Order = attribute.Order,
					IsFooter = attribute.IsFooter,
					CacheMode = attribute.CacheMode
				};

				_navigationItemRegistry[attribute.Key] = navigationItem;

				if (attribute.IsFooter)
				{
					_footerNavigationItems.Add(navigationItem);
				}
				else
				{
					_mainNavigationItems.Add(navigationItem);
				}

				_logger.LogDebug("Discovered navigation page: {Key} -> {Type} (CacheMode: {CacheMode})",
					attribute.Key, pageType.FullName, attribute.CacheMode);
			}

			_mainNavigationItems.Sort((a, b) => a.Order.CompareTo(b.Order));
			_footerNavigationItems.Sort((a, b) => a.Order.CompareTo(b.Order));

			_logger.LogInformation(
				"Page discovery complete. Found {MainCount} main items and {FooterCount} footer items.",
				_mainNavigationItems.Count,
				_footerNavigationItems.Count);
		}
		private Page GetOrCreatePage(string pageKey, Type pageType, PageCacheMode cacheMode)
		{
			// If caching is disabled, always create a fresh instance
			if (cacheMode == PageCacheMode.Disabled)
			{
				_logger.LogDebug("Creating fresh instance of '{PageKey}' (caching disabled).", pageKey);
				return (Page)_serviceProvider.GetRequiredService(pageType);
			}

			// If we have a cached instance, return it
			if (_pageCache.TryGetValue(pageKey, out var cachedPage))
			{
				_logger.LogDebug("Retrieved cached instance of '{PageKey}'.", pageKey);
				return cachedPage;
			}

			// Create a new instance and cache it
			var newPage = (Page)_serviceProvider.GetRequiredService(pageType);
			_pageCache[pageKey] = newPage;
			_logger.LogDebug("Created and cached new instance of '{PageKey}'.", pageKey);

			return newPage;
		}
		private void ResetNavigationProperties(Page page)
		{
			Debug.WriteLine($"[NavigationService.ResetNavigationProperties] ENTERED for page type: {page.GetType().Name}");

			// Try to get the ViewModel from the page's DataContext or a ViewModel property
			object? viewModel = page.DataContext;

			Debug.WriteLine($"[NavigationService.ResetNavigationProperties] DataContext is: {viewModel?.GetType().Name ?? "null"}");

			if (viewModel is null)
			{
				// Try to find a property named "ViewModel" on the page
				var viewModelProperty = page.GetType().GetProperty("ViewModel");
				Debug.WriteLine($"[NavigationService.ResetNavigationProperties] ViewModel property found: {viewModelProperty is not null}");

				if (viewModelProperty is not null)
				{
					viewModel = viewModelProperty.GetValue(page);
					Debug.WriteLine($"[NavigationService.ResetNavigationProperties] ViewModel property value is: {viewModel?.GetType().Name ?? "null"}");
				}
			}

			if (viewModel is null)
			{
				Debug.WriteLine($"[NavigationService.ResetNavigationProperties] No ViewModel found, skipping property reset");
				return; // No ViewModel found, nothing to reset
			}

			// Find all properties marked with [ResetOnNavigate]
			var propertiesToReset = viewModel.GetType()
				.GetProperties(BindingFlags.Public | BindingFlags.Instance)
				.Where(p => p.GetCustomAttribute<ResetOnNavigateAttribute>() is not null)
				.ToList();

			Debug.WriteLine($"[NavigationService.ResetNavigationProperties] Found {propertiesToReset.Count} properties to reset on {viewModel.GetType().Name}");

			foreach (var prop in propertiesToReset)
			{
				Debug.WriteLine($"[NavigationService.ResetNavigationProperties] Property to reset: {prop.Name}");
			}

			if (propertiesToReset.Count == 0)
			{
				Debug.WriteLine($"[NavigationService.ResetNavigationProperties] No properties marked with [ResetOnNavigate], exiting");
				return; // No properties to reset
			}

			// Reset each marked property to its default value
			foreach (var property in propertiesToReset)
			{
				if (!property.CanWrite)
				{
					Debug.WriteLine($"[NavigationService.ResetNavigationProperties] WARNING: Property '{property.Name}' on '{viewModel.GetType().Name}' is marked with [ResetOnNavigate] but is read-only.");
					continue;
				}

				try
				{
					var oldValue = property.GetValue(viewModel);

					// Get the default value for this property's type (null for reference types, 0 for int, etc.)
					var defaultValue = property.PropertyType.IsValueType
						? Activator.CreateInstance(property.PropertyType)
						: null;

					property.SetValue(viewModel, defaultValue);

					Debug.WriteLine($"[NavigationService.ResetNavigationProperties] Reset property '{property.Name}' on '{viewModel.GetType().Name}' from '{oldValue ?? "null"}' to '{defaultValue ?? "null"}'.");
				}
				catch (Exception ex)
				{
					Debug.WriteLine($"[NavigationService.ResetNavigationProperties] ERROR: Failed to reset property '{property.Name}' on '{viewModel.GetType().Name}': {ex.Message}");
				}
			}
		}
		private void PopulateNavigationView()
		{
			if (_navigationView is null)
			{
				return;
			}

			_navigationView.MenuItems.Clear();
			foreach (var item in _mainNavigationItems)
			{
				_navigationView.MenuItems.Add(CreateNavigationViewItem(item));
			}

			_navigationView.FooterMenuItems.Clear();
			foreach (var item in _footerNavigationItems)
			{
				_navigationView.FooterMenuItems.Add(CreateNavigationViewItem(item));
			}
		}
		private static NavigationViewItem CreateNavigationViewItem(NavigationItem item)
		{
			return new NavigationViewItem
			{
				Content = item.DisplayName,
				Icon = new SymbolIcon(item.Icon),
				Tag = item.Key
			};
		}
		private void UpdateSelectedItem(string pageKey)
		{
			if (_navigationView is null)
			{
				return;
			}

			var allItems = _navigationView.MenuItems
				.Concat(_navigationView.FooterMenuItems)
				.OfType<NavigationViewItem>();

			var targetItem = allItems.FirstOrDefault(i => i.Tag as string == pageKey);

			if (targetItem is not null)
			{
				_navigationView.SelectedItem = targetItem;
			}
		}
	}
}