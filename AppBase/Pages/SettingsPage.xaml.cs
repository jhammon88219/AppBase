using AppBase.Pages.SettingsPages;
using AppBase.Services.Navigation;
using AppBase.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace AppBase.Pages
{
	public sealed partial class SettingsPage : Page
	{
		// Private Fields
		private readonly IServiceProvider _serviceProvider;

		// Public Fields
		public SettingsViewModel ViewModel { get; }

		public SettingsPage(SettingsViewModel viewModel, IServiceProvider serviceProvider)
		{
			ViewModel = viewModel;
			_serviceProvider = serviceProvider;
			InitializeComponent();
			DataContext = ViewModel;
			Loaded += OnLoaded;
		}

		// Event Handlers
		private void OnLoaded(object sender, RoutedEventArgs e)
		{
			// Select the first category — fires SelectionChanged which handles the actual navigation.
			SettingsCategoryNavigationView.SelectedItem = SettingsCategoryNavigationView.MenuItems[0];
		}
		private async void OnCategorySelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
		{
			if (args.SelectedItem is not NavigationViewItem item || item.Tag is not string tag)
			{
				return;
			}

			Page? subPage = tag switch
			{
				"Theme" => _serviceProvider.GetService<ThemeSettingsPage>(),
				_ => null
			};

			// Always update frame content — null clears it (e.g. General placeholder)
			SettingsContentFrame.Content = subPage;

			if (subPage?.DataContext is INavigationAware aware)
			{
				await aware.OnNavigatedToAsync(new NavigationContext());
			}
		}
	} 
}
