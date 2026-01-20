using System;
using System.Threading.Tasks;

namespace AppBase.Services.Navigation
{
	public class NavigationBlocker
	{
		public string Title { get; }
		public string Message { get; }
		public Func<Task>? CancelWorkAsync { get; }

		public NavigationBlocker(string title, string message, Func<Task>? cancelWorkAsync = null)
		{
			Title = title;
			Message = message;
			CancelWorkAsync = cancelWorkAsync;
		}
	}
}
