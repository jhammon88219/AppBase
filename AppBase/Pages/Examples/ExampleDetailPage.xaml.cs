using AppBase.Services.Navigation;
using AppBase.ViewModels.Examples;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages.Examples
{
	/// <summary>
	/// An empty page that can be used on its own or navigated to within a Frame.
	/// </summary>
	[NavigationPage(Key = "ExDetail", DisplayName = "ExDetail", Icon = Symbol.Document, Order = 2, IsFooter = false, ReceivesParameters = true)]
	public sealed partial class ExampleDetailPage : Page
	{
		public ExampleDetailViewModel ViewModel { get; }

		public ExampleDetailPage(ExampleDetailViewModel viewModel)
		{
			ViewModel = viewModel;
			InitializeComponent();
			this.DataContext = ViewModel;
		}

		public void ReceiveParameters(object? parameter)
		{
			if (parameter is string itemName)
			{
				ViewModel.LoadItem(itemName);
			}
		}
	}
}
