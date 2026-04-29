using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace AppBase.Services.Navigation
{
	public interface INavigationService
	{
		/// <summary>
		/// Checks if navigation back can happen.
		/// </summary>
		bool CanNavigateBack { get; }
		/// <summary>
		/// The currently displayed Page.
		/// </summary>
		string? CurrentPageKey { get; }
		/// <summary>
		/// Init. the Nav. service with the required Frame and optional NavigationView.
		/// </summary>
		/// <param name="frame">The Frame control used for page navigation.</param>
		/// <param name="navigationView">Optional NavigationView to synchronize with navigation state.</param>
		void Initialize(Frame frame, NavigationView? navigationView = null);
		/// <summary>
		/// Gets whether the service has been initialized with a Frame.
		/// </summary>
		bool IsInitialized { get; }
		/// <summary>
		/// Navigate to the desired Page by PageKey, with an optional nav parameter and the ability to clear the back stack.
		/// </summary>
		/// <param name="pageKey">The key identifying the target page.</param>
		/// <param name="parameter">Optional parameter to pass to the target page.</param>
		/// <param name="clearStack">If true, clears the back stack before navigating.</param>
		/// <returns>True if navigation succeeded; false otherwise.</returns>
		Task<bool> NavigateToAsync(string pageKey, object? parameter = null, bool clearStack = false);
		/// <summary>
		/// Navigate to the previous Page with the back button.
		/// </summary>
		/// <returns>True if navigation succeeded; false if back stack was empty or navigation was blocked.</returns>
		Task<bool> GoBackAsync();
		/// <summary>
		/// Fires when navigation to a new Page completes. Passes the new PageKey.
		/// </summary>
		event EventHandler<string>? Navigated;
		/// <summary>
		/// Register a page type with a key for navigation.
		/// </summary>
		/// <param name="pageKey">The key to identify the page.</param>
		/// <param name="pageType">The Type of the page.</param>
		void RegisterPage(string pageKey, Type pageType);
		/// <summary>
		/// Synchronizes the NavigationView selection with the current page.
		/// </summary>
		void SyncNavigationViewSelection();
		/// <summary>
		/// Gets the registered Type for a given pageKey.
		/// </summary>
		Type? GetPageType(string pageKey);
	}
}
