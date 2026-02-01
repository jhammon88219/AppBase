using AppBase.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages
{
	public sealed partial class AboutPage : Page
	{
		public AboutViewModel ViewModel { get; }

		public AboutPage(AboutViewModel viewModel)
		{
			ViewModel = viewModel;
			InitializeComponent();
			DataContext = ViewModel;
		}

		private void TextBox_FocusDisengaged(Control sender, FocusDisengagedEventArgs args)
		{

        }
    }
}
