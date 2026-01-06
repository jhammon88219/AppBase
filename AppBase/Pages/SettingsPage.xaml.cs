using AppBase.Services.Navigation;
using AppBase.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages
{
	[NavigationPage(Key = "Settings", DisplayName = "Settings", Icon = Symbol.Setting, Order = 1, IsFooter = true)]
	public sealed partial class SettingsPage : Page
	{
		public SettingsViewModel ViewModel { get; }

		public SettingsPage(SettingsViewModel viewmodel)
		{
			ViewModel = viewmodel;
			InitializeComponent();
		}
	}
}
