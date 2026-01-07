using AppBase.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace AppBase.ViewModels
{
	public partial class HomeViewModel : ObservableObject
	{
		[ObservableProperty] private string _pageTitle = "Home";

		[ObservableProperty]
		[property: ResetOnNavigate]
		private string? _selectedItem;

		public ObservableCollection<string> Items { get; }

		public HomeViewModel()
		{
			Items = new ObservableCollection<string>();
			for (int i = 1; i <= 50; i++)
			{
				Items.Add($"Item {i}");
			}
		}
	}
}
