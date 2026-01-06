using AppBase.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Pages
{
	public sealed partial class NavigationShellPage : Page
	{
		/* Dependencies */
		public NavigationShellViewModel ViewModel { get;}

		/* Ctor */
		public NavigationShellPage(NavigationShellViewModel viewModel)
		{
			this.ViewModel = viewModel;
			InitializeComponent();

			this.Loaded += (_, _) => OnLoaded();
		}

		/* Page */
		private void OnLoaded()
		{
			ViewModel.NavigationService.Initialize(ShellFrame, ShellNavigationView); // Wire up the Frame and NavigationView to the service
			ViewModel.NavigationService.NavigateTo("Home");                          // Navigate to the initial page

			ShellFrame.Focus(FocusState.Programmatic); // Keeps the hamburger button from being tab selected when the app loads.
		}

		/* NavigationView */
		private void OnItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
		{
			// Menu item clicked - get the page key from the Tag and navigate
			if (args.InvokedItemContainer?.Tag is string pageKey)
			{
				ViewModel.NavigationService.NavigateTo(pageKey);
			}
		}
		private void OnBackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args)
		{
			ViewModel.NavigationService.GoBack();
		}
	}
}
