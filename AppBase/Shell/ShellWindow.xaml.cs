using AppBase.Constants;
using AppBase.Core.Services.Theme.Native;
using AppBase.Core.Services.Theme.Theory;
using AppBase.Services.Dialog;
using AppBase.Services.Navigation;
using AppBase.Shell;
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
		private readonly INativeBackdropService _nativeBackdropService;
		private readonly INativeAccentColorService _nativeAccentColorService;
		private readonly ITheoryThemeService _theoryThemeService;

		// Constructor
		public ShellWindow(IDialogService dialogService,
			               INavigationService navigationService,
						   INativeThemeService nativeThemeService,
						   INativeBackdropService nativeBackdropService,
						   INativeAccentColorService nativeAccentColorService,
						   ITheoryThemeService theoryThemeService,
						   ShellViewModel viewModel)
		{
			InitializeComponent();
			this.ExtendsContentIntoTitleBar = true;
			this.SetTitleBar(AppTitleBar);

			_dialogService = dialogService;
			_navigationService = navigationService;
			_nativeThemeService = nativeThemeService;
			_nativeBackdropService = nativeBackdropService;
			_nativeAccentColorService = nativeAccentColorService;
			_theoryThemeService = theoryThemeService;
			ViewModel = viewModel;

			ShellRootGrid.Loaded += OnLoaded;
		}

		// Event Handlers
		private async void OnLoaded(object sender, RoutedEventArgs e)
		{
			_dialogService.Initialize(ShellRootGrid.XamlRoot);

			_theoryThemeService.Initialize(ShellRootGrid);
			_nativeThemeService.Initialize(this, ShellRootGrid);
			_nativeBackdropService.Initialize(this, ShellRootGrid);
			_nativeAccentColorService.Initialize(ShellRootGrid);

			_navigationService.Initialize(ShellNavigationViewFrame, ShellNavigationView);

			await _navigationService.NavigateToAsync(PageKeys.Home);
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