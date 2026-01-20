using AppBase.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages
{
	public sealed partial class HomePage : Page
	{
		public HomeViewModel ViewModel { get; }

		public HomePage(HomeViewModel viewModel)
		{
			ViewModel = viewModel;
			InitializeComponent();
			this.DataContext = ViewModel;
		}
	}
}
