using AppBase.Services.Dialog;
using AppBase.Services.Navigation;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AppBase
{
	public sealed partial class ShellWindow : Window
	{
		private readonly IDialogService _dialogService;
		private readonly INavigationService _navigationService;

		public ShellWindow(IDialogService dialogService, INavigationService navigationService)
		{
			InitializeComponent();
			_dialogService = dialogService;
			_navigationService = navigationService;
			ShellRootGrid.Loaded += OnLoaded;
		}

		private async void OnLoaded(object sender, RoutedEventArgs e)
		{
			_dialogService.Initialize(ShellRootGrid.XamlRoot);
			_navigationService.Initialize(ShellNavigationViewFrame, ShellNavigationView);
			await _navigationService.NavigateToAsync(PageKey.Home);
		}

		private async void OnNavigationSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
		{
			if (args.SelectedItem is NavigationViewItem item && item.Tag is string pageKey)
			{
				await _navigationService.NavigateToAsync(pageKey);
			}
		}
	}
}
