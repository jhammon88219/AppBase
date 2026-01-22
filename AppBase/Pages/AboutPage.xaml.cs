using AppBase.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages
{
	public sealed partial class AboutPage : Page
	{
		public AboutViewModel ViewModel { get; }

		public AboutPage(AboutViewModel viewmodel)
		{
			ViewModel = viewmodel;
			InitializeComponent();
			DataContext = ViewModel;
		}
	}
}
