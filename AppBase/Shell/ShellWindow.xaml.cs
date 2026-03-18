using AppBase.Constants;
using AppBase.Core.Services.Theme;
using AppBase.Services.Dialog;
using AppBase.Services.Navigation;
using AppBase.Services.Settings;
using AppBase.Shell;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// Step 7 Added private field..ctor 2 line, and 1 line in Onloaded...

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
		// Step 7 Added this...with ctor
		private readonly ITheoryThemeService _theoryThemeService;
		private readonly ISettingsService _settingsService;

		// Constructor
		public ShellWindow(IDialogService dialogService,
			               INavigationService navigationService,
						   INativeThemeService nativeThemeService,
						   INativeBackdropService nativeBackdropService,
						   INativeAccentColorService nativeAccentColorService,
						   ITheoryThemeService theoryThemeService,
						   ISettingsService settingsService,
						   ShellViewModel viewModel)
		{
			InitializeComponent();
			this.ExtendsContentIntoTitleBar = true;

			_dialogService = dialogService;
			_navigationService = navigationService;
			_nativeThemeService = nativeThemeService;
			_nativeBackdropService = nativeBackdropService;
			_nativeAccentColorService = nativeAccentColorService;
			_theoryThemeService = theoryThemeService; // Added this..with ctor depen...
			_settingsService = settingsService;
			ViewModel = viewModel;

			ShellRootGrid.Loaded += OnLoaded;
		}

		// Event Handlers
		private async void OnLoaded(object sender, RoutedEventArgs e)
		{
			_dialogService.Initialize(ShellRootGrid.XamlRoot);

			// Theme must initialize first — backdrop subscribes to ActualThemeChanged.
			_nativeThemeService.Initialize(this, ShellRootGrid);
			_nativeBackdropService.Initialize(this, ShellRootGrid);
			_nativeAccentColorService.Initialize(ShellRootGrid);

			_theoryThemeService.Initialize(ShellRootGrid);  // Added this line !!!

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