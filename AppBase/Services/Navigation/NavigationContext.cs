using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppBase.Services.Navigation
{
	/// <summary>
	/// Provides context information to pages during navigation lifecycle events.
	/// Passed to INavigationAware.OnNavigatedTo and OnNavigatingFrom methods.
	/// </summary>
	public sealed class NavigationContext
	{
		/// <summary>
		/// The page key being navigated from (null on first navigation).
		/// </summary>
		public string? SourcePageKey { get; init; }

		/// <summary>
		/// The page key being navigated to.
		/// </summary>
		public required string TargetPageKey { get; init; }

		/// <summary>
		/// The parameter passed to the navigation (null if none).
		/// </summary>
		public object? Parameter { get; init; }

		/// <summary>
		/// True if this navigation is a back navigation.
		/// </summary>
		public bool IsBackNavigation { get; init; }
	}
}
