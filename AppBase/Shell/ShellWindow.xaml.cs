using AppBase.Constants;
using AppBase.Core.Constants;
using AppBase.Core.Services.Theme;
using AppBase.Services.Dialog;
using AppBase.Services.Navigation;
using AppBase.Services.Settings;
using AppBase.Shell;
using AppBase.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AppBase
{
	public sealed partial class ShellWindow : Window
	{
		public ShellViewModel ViewModel { get; }

		// Private Fields
		private readonly IDialogService _dialogService;
		private readonly INavigationService _navigationService;
		private readonly INativeThemeService _nativeThemeService;
		private readonly ISettingsService _settingsService;

		// Constructor
		public ShellWindow(IDialogService dialogService,
			               INavigationService navigationService,
						   INativeThemeService nativeThemeService,
						   ISettingsService settingsService,
						   ShellViewModel viewModel)
		{
			InitializeComponent();
			this.ExtendsContentIntoTitleBar = true;

			_dialogService = dialogService;
			_navigationService = navigationService;
			_nativeThemeService = nativeThemeService;
			_settingsService = settingsService;
			ViewModel = viewModel;

			ShellRootGrid.Loaded += OnLoaded;
		}

		// Event Handlers
		private async void OnLoaded(object sender, RoutedEventArgs e)
		{
			_dialogService.Initialize(ShellRootGrid.XamlRoot);
			_navigationService.Initialize(ShellNavigationViewFrame, ShellNavigationView);
			_nativeThemeService.Initialize(this, ShellRootGrid);

			await _navigationService.NavigateToAsync(PageKeys.Home); //! Add setting for StartupPage...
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