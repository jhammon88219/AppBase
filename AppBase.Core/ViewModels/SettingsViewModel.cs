using AppBase.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

// THIS IS THE ACTUAL SETTINGS PAGE, IT CONTAINS THE NESTED NavigationView FOR SETTINGS CATEGORIES.
// SETTINGS ARE NOT PLACED HERE.

namespace AppBase.ViewModels
{
	public partial class SettingsViewModel : ObservableObject, INavigationAware, INavigationGuard
	{
		// Private Fields
		private readonly ILogger<SettingsViewModel> _logger;

		// CTOR --------------------------------------------------
		public SettingsViewModel(ILogger<SettingsViewModel> logger)
		{
			_logger = logger;

			_logger.LogInformation("SettingsViewModel constructed.");
		}

		// Interface Obligations
		/// INavigationAware
		public Task OnNavigatedToAsync(NavigationContext context)
		{
			_logger.LogDebug("Navigated to Settings.");
			return Task.CompletedTask;
		}
		/// INavigationGuard
		public NavigationBlocker? GetNavigationBlocker()
		{
			return null;
		}
	}
}