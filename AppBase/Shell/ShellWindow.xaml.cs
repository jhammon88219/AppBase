using AppBase.Constants;
using AppBase.Core.Services.Theme;
using AppBase.Services.Dialog;
using AppBase.Services.Navigation;
using AppBase.Services.Settings;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.UI;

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
			_themeService.Initialize(this);
			_themeService.ThemeChanged += OnThemeChanged;

			_dialogService.Initialize(ShellRootGrid.XamlRoot);
			_navigationService.Initialize(ShellNavigationViewFrame, ShellNavigationView);

			// Apply saved theme settings AFTER Initialize
			_themeService.CurrentTheme = _settingsService.Settings.ThemeMode;
			_themeService.CurrentBackdrop = _settingsService.Settings.BackdropType;
			_themeService.UseCustomAccentColor = _settingsService.Settings.UseCustomAccentColor;
			_themeService.CustomAccentColor = Color.FromArgb(
				_settingsService.Settings.AccentColorA,
				_settingsService.Settings.AccentColorR,
				_settingsService.Settings.AccentColorG,
				_settingsService.Settings.AccentColorB);

			// Explicitly sync both elements
			ShellRootGrid.RequestedTheme = _themeService.ActualTheme;
			ShellNavigationView.RequestedTheme = _themeService.ActualTheme;

			// Explicitly sync NavigationView theme after settings are applied
			ShellNavigationView.RequestedTheme = _themeService.ActualTheme;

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
		private void OnThemeChanged(object? sender, ElementTheme theme)
		{
			// Force NavigationView to re-evaluate its theme resources
			ShellNavigationView.RequestedTheme = ElementTheme.Default;
			ShellNavigationView.RequestedTheme = theme;
		}
	}
}
