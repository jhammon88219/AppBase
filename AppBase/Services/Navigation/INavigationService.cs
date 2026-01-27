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
}
