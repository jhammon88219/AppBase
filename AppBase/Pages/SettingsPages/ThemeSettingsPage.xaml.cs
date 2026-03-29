using AppBase.Core.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages.SettingsPages
{
	public sealed partial class ThemeSettingsPage : Page
	{
		public ThemeSettingsViewModel ViewModel { get; }

		public ThemeSettingsPage(ThemeSettingsViewModel viewModel)
		{
			ViewModel = viewModel;
			InitializeComponent();
			DataContext = ViewModel;
		}
	}
}
