using MicroScada.Core.ViewModels;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages
{
	public sealed partial class DeviceManagerPage : Page
	{
		public DeviceManagerViewModel ViewModel { get; }

		public DeviceManagerPage(DeviceManagerViewModel viewModel)
		{
			ViewModel = viewModel;
			InitializeComponent();
			DataContext = ViewModel;
			ViewModel.SetDispatcherQueue(DispatcherQueue.GetForCurrentThread());
		}
	}
}
