using AppBase.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace AppBase.ViewModels
{
	public partial class HomeViewModel : ObservableObject, INavigationAware, INavigationGuard
	{
		// Private Fields
		private readonly ILogger<HomeViewModel> _logger;

		// Observable Properties
		[ObservableProperty] private string _pageTitle = "Home Page";

		// Constructor
		public HomeViewModel(ILogger<HomeViewModel> logger)
		{
			_logger = logger;
			_logger.LogInformation("HomeViewModel constructed.");
		}

		// Navigation
		/// INavigationAware
		public Task OnNavigatedToAsync(NavigationContext context)
		{
			_logger.LogDebug("Navigated to Home.");
			return Task.CompletedTask;
		}
		/// INavigationGuard
		public NavigationBlocker? GetNavigationBlocker()
		{
			return null;
		}
	}
}
