using AppBase.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppBase.ViewModels.Examples
{
	public partial class ExampleDetailViewModel : ObservableObject, INavigationAware
	{
		[ObservableProperty] private string _pageTitle = "Detail";
		[ObservableProperty] private string? _itemName;
		[ObservableProperty] private string? _itemDescription;

		public void LoadItem(string itemName)
		{
			ItemName = itemName;
			ItemDescription = $"You selected '{itemName}'. This demonstrates navigation with parameters!";
		}

		// INavigationAware
		public void OnNavigatedTo(NavigationContext context)
		{
			// Do something when Page is navigated to.
		}
		public void OnNavigatingFrom(NavigationContext context)
		{
			// Save draft, cleanup, etc.
		}
	}
}
