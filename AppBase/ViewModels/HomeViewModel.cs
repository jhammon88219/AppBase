using AppBase.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace AppBase.ViewModels
{
	public partial class HomeViewModel : ObservableObject
	{
		private readonly INavigationService _navigationService;

		[ObservableProperty]
		private string _pageTitle = "Home";

		[ObservableProperty]
		[property: ResetOnNavigate]
		private string? _selectedItem;

		public ObservableCollection<string> Items { get; }

		public INavigationService NavigationService => _navigationService;

		public HomeViewModel(INavigationService navigationService)
		{
			_navigationService = navigationService;

			Items = new ObservableCollection<string>();
			for (int i = 1; i <= 50; i++)
			{
				Items.Add($"Item {i}");
			}
		}
	}
}
