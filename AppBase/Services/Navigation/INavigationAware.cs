using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppBase.Services.Navigation
{
	/// <summary>
	/// Interface for pages or ViewModels that want to respond to navigation lifecycle events.
	/// This is optional - only implement if you need to react to navigation.
	/// 
	/// <para><b>Common use cases:</b></para>
	/// <list type="bullet">
	///   <item>Refresh data when returning to a page</item>
	///   <item>Save draft state before leaving</item>
	///   <item>Clean up resources or subscriptions</item>
	///   <item>Log analytics events on page views</item>
	/// </list>
	/// 
	/// <para><b>Implementation options:</b></para>
	/// You can implement this on either the Page or the ViewModel.
	/// The NavigationService checks both.
	/// 
	/// <para><b>Example usage:</b></para>
	/// <code>
	/// public class MyViewModel : ObservableObject, INavigationAware
	/// {
	///     public void OnNavigatedTo(NavigationContext context)
	///     {
	///         // Refresh data, especially if returning via back navigation
	///         if (context.IsBackNavigation)
	///         {
	///             RefreshData();
	///         }
	///     }
	///     
	///     public void OnNavigatingFrom(NavigationContext context)
	///     {
	///         // Save draft, cancel pending operations, etc.
	///         SaveDraft();
	///     }
	/// }
	/// </code>
	/// </summary>
	public interface INavigationAware
	{
		/// <summary>
		/// Called after the page has been navigated to and is now the active page.
		/// Use this to load data, start animations, or restore state.
		/// </summary>
		/// <param name="context">Context about the navigation, including source page and parameters.</param>
		void OnNavigatedTo(NavigationContext context);

		/// <summary>
		/// Called before navigating away from this page.
		/// Use this to save state, cancel operations, or clean up resources.
		/// </summary>
		/// <param name="context">Context about the navigation, including target page.</param>
		void OnNavigatingFrom(NavigationContext context);
	}
}
