using System;
using System.Threading.Tasks;

namespace AppBase.Services.Navigation
{
	/// <summary>
	/// Represents a reason why navigation should be blocked, typically due to unsaved work.
	/// </summary>
	public class NavigationBlocker
	{
		/// <summary>
		/// The title shown in the blocking dialog.
		/// </summary>
		public string Title { get; }
		/// <summary>
		/// The message explaining why navigation is blocked.
		/// </summary>
		public string Message { get; }
		/// <summary>
		/// Optional callback to cancel/cleanup work if user chooses to leave anyway.
		/// </summary>
		public Func<Task>? CancelWorkAsync { get; }

		/// <summary>
		/// Creates a new navigation blocker.
		/// </summary>
		/// <param name="title">The title shown in the blocking dialog.</param>
		/// <param name="message">The message explaining why navigation is blocked.</param>
		/// <param name="cancelWorkAsync">Optional callback to cancel/cleanup work if user chooses to leave.</param>
		public NavigationBlocker(string title, string message, Func<Task>? cancelWorkAsync = null)
		{
			Title = title;
			Message = message;
			CancelWorkAsync = cancelWorkAsync;
		}
	}
}
