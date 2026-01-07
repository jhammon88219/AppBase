using AppBase.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace AppBase.ViewModels
{
	public partial class HomeViewModel : ObservableObject
	{
		private static int _instanceCounter = 0;
		private readonly int _instanceId;

		[ObservableProperty] private string _pageTitle = "Home";

		// This property will be reset to null each time we navigate to the page
		[ObservableProperty]
		[property: ResetOnNavigate]
		private string? _selectedItem;

		public ObservableCollection<string> Items { get; }

		public HomeViewModel()
		{
			_instanceId = ++_instanceCounter;
			Debug.WriteLine($"[HomeViewModel] Instance #{_instanceId} created");

			// Create a list of 50 items so we can test scrolling
			Items = new ObservableCollection<string>();
			for (int i = 1; i <= 50; i++)
			{
				Items.Add($"Item {i}");
			}
		}
	}
}
