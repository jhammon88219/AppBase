using AppBase.Services.Navigation;
using AppBase.ViewModels;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics;

namespace AppBase.Pages
{
	//[NavigationPage(Key = "Home", DisplayName = "Home", Icon = Symbol.Home, Order = 1, IsFooter = false)]
	//public sealed partial class HomePage : Page
	//{
	//	private static int _pageInstanceCounter = 0;
	//	private readonly int _pageInstanceId;

	//	public HomeViewModel ViewModel { get; }

	//	public HomePage(HomeViewModel viewModel)
	//	{
	//		_pageInstanceId = ++_pageInstanceCounter;
	//		ViewModel = viewModel;

	//		Debug.WriteLine($"[HomePage] Instance #{_pageInstanceId} created");

	//		InitializeComponent();
	//	}

	//	private void TestListView_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	//	{
	//		if (TestListView.SelectedItem is string item)
	//		{
	//			Debug.WriteLine($"[HomePage #{_pageInstanceId}] Selected: {item}");
	//		}
	//	}
	//}

	[NavigationPage(Key = "Home", DisplayName = "Home", Icon = Symbol.Home,
					Order = 1, IsFooter = false, CacheMode = PageCacheMode.Enabled)]
	public sealed partial class HomePage : Page
	{
		private static int _pageInstanceCounter = 0;
		private readonly int _pageInstanceId;

		public HomeViewModel ViewModel { get; }

		public HomePage(HomeViewModel viewModel)
		{
			_pageInstanceId = ++_pageInstanceCounter;
			ViewModel = viewModel;

			Debug.WriteLine($"[HomePage] Instance #{_pageInstanceId} created");

			InitializeComponent();

			// Set DataContext so ResetNavigationProperties can find the ViewModel
			this.DataContext = ViewModel;
		}

		private void TestListView_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (TestListView.SelectedItem is string item)
			{
				ViewModel.SelectedItem = item;
				Debug.WriteLine($"[HomePage #{_pageInstanceId}] Selected: {item}");
			}
		}
	}
}
