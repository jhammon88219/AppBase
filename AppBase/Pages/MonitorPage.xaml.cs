using MicroScada.Core.ViewModels;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages
{
	public sealed partial class MonitorPage : Page
	{
		public MonitorViewModel ViewModel { get; }

		public MonitorPage(MonitorViewModel viewModel)
		{
			ViewModel = viewModel;
			InitializeComponent();
			DataContext = ViewModel;
			ViewModel.SetDispatcherQueue(DispatcherQueue.GetForCurrentThread());
		}
	}
}
