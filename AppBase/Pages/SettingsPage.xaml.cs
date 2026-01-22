using AppBase.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages
{
	public sealed partial class SettingsPage : Page
	{
		public SettingsViewModel ViewModel { get; }

		public SettingsPage(SettingsViewModel viewmodel)
		{
			ViewModel = viewmodel;
			InitializeComponent();
			DataContext = ViewModel;
		}
	}
}
