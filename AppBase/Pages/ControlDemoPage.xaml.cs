using AppBase.Core.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages
{
	public sealed partial class ControlDemoPage : Page
	{
		public ControlDemoViewModel ViewModel { get; }

		public ControlDemoPage(ControlDemoViewModel viewModel)
		{
			ViewModel = viewModel;
			InitializeComponent();
			DataContext = ViewModel;
		}
	}
}
