using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;

namespace AppBase.ViewModels
{
	public partial class HomeViewModel : ObservableObject
	{
		[ObservableProperty] private string _pageTitle = "Home Page";

		public HomeViewModel(ILogger<HomeViewModel> logger)
		{
			logger.LogInformation("Home ViewModel Started...");
		}
	}
}
