using AppBase.Services.Navigation;
using AppBase.ViewModels.Examples;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages.Examples
{
	// PAGE DECORATION
	[NavigationPage(Key = "ExDetail",
		            DisplayName = "ExDetail",
		            Icon = Symbol.Document,
		            Order = 2,
		            IsFooter = false,
		            CacheMode = PageCacheMode.Enabled,
					ReceivesParameters = true)]
	public sealed partial class ExampleDetailPage : Page, INavigationParameterReceiver
	{
		public ExampleDetailViewModel ViewModel { get; }

		public ExampleDetailPage(ExampleDetailViewModel viewModel)
		{
			ViewModel = viewModel;
			InitializeComponent();
			this.DataContext = ViewModel;
		}

		// NAV PARAMETERS
		public void ReceiveParameters(object? parameter)
		{
			if (parameter is string itemName)
			{
				ViewModel.LoadItem(itemName);
			}
		}
	}
}
