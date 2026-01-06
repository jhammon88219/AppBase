using AppBase.Services.Navigation;
using AppBase.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages
{
	[NavigationPage(Key = "About", DisplayName = "About", Icon = Symbol.Help, Order = 2, IsFooter = true)]
	public sealed partial class AboutPage : Page
	{
		public AboutViewModel ViewModel { get; }

		public AboutPage(AboutViewModel viewmodel)
		{
			ViewModel = viewmodel;
			InitializeComponent();
		}
	}
}
