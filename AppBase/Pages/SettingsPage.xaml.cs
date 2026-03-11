using AppBase.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages
{
	public sealed partial class SettingsPage : Page
	{
		public SettingsViewModel ViewModel { get; }

		public SettingsPage(SettingsViewModel viewModel)
		{
			ViewModel = viewModel;
			InitializeComponent();
			DataContext = ViewModel;
		}
	} 
}
