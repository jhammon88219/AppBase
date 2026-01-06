using AppBase.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace AppBase.ViewModels
{
	public partial class NavigationShellViewModel : ObservableObject
	{
		private readonly INavigationService _navigationService;
		public INavigationService NavigationService => _navigationService;

		public NavigationShellViewModel(INavigationService navigationService)
		{
			_navigationService = navigationService;

			_navigationService.Navigated += OnNavigated;
		}

		public bool CanGoBack => _navigationService.CanGoBack;

		private void OnNavigated(object? sender, EventArgs e)
		{
			OnPropertyChanged(nameof(CanGoBack));
		}
	}
}
