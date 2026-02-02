using AppBase.Constants;
using AppBase.Core.Services.Theme;
using AppBase.Services.Dialog;
using AppBase.Services.Navigation;
using AppBase.Services.Settings;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AppBase
{
	public sealed partial class ShellWindow : Window
	{
		// Private Fields
		private readonly IDialogService _dialogService;
		private readonly INavigationService _navigationService;
		private readonly IThemeService _themeService;
		private readonly ISettingsService _settingsService;

		// Constructor
		public ShellWindow(IDialogService dialogService, INavigationService navigationService, IThemeService themeService, ISettingsService settingsService)
		{
			InitializeComponent();

			_dialogService = dialogService;
			_navigationService = navigationService;
			_themeService = themeService;
			_settingsService = settingsService;

			ShellRootGrid.Loaded += OnLoaded;
		}

		// Event Handlers
		private async void OnLoaded(object sender, RoutedEventArgs e)
		{
			_dialogService.Initialize(ShellRootGrid.XamlRoot);
			_navigationService.Initialize(ShellNavigationViewFrame, ShellNavigationView);

			await _navigationService.NavigateToAsync(PageKeys.About);
		}
		private async void OnNavigationSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
		{
			string? pageKey = null;

			if (args.IsSettingsSelected)
			{
				pageKey = PageKeys.Settings;
			}
			else if (args.SelectedItem is NavigationViewItem item && item.Tag is string tag)
			{
				pageKey = tag;
			}

			if (pageKey != null)
			{
				bool success = await _navigationService.NavigateToAsync(pageKey);
				if (!success)
				{
					_navigationService.SyncNavigationViewSelection();
				}
			}
		}
		private async void OnBackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args)
		{
			await _navigationService.GoBackAsync();
		}
	}
}
