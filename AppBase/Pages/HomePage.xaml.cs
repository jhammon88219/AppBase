using AppBase.Services.Navigation;
using AppBase.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages
{
	[NavigationPage(Key = "Home",
		            DisplayName = "Home",
		            Icon = Symbol.Home, Order = 1,
		            IsFooter = false,
		            CacheMode = PageCacheMode.Enabled,
		            ReceivesParameters = false)]
	public sealed partial class HomePage : Page
	{
		public HomeViewModel ViewModel { get; }

		public HomePage(HomeViewModel viewModel)
		{
			ViewModel = viewModel;
			InitializeComponent();
			this.DataContext = ViewModel;
		}

		private void TestListView_OnItemClick(object sender, ItemClickEventArgs e)
		{
			if (e.ClickedItem is string itemName)
			{
				// Navigate to Detail page with the item name as a parameter
				ViewModel.NavigationService.NavigateTo("ExDetail", itemName);
			}
		}
	}
}
