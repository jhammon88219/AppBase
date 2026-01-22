using AppBase.Services.Dialog;
using AppBase.Services.Navigation;
using AppBase.Services.Navigation.Interfaces;
using AppBase.Services.Settings;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace AppBase.ViewModels
{
	public partial class AboutViewModel : ObservableObject, INavigationAware, INavigationGuard
	{
		private	readonly ILogger _logger;
		private readonly IDialogService _dialogService;
		private readonly ISettingsService _settingsService;

		[ObservableProperty] private string _pageTitle = "About";
		[ObservableProperty] private string _feedbackText = string.Empty;
		[ObservableProperty] private string _appBaseDescription = "AppBase is a WinUI application template with pre-built services for logging, settings, dialogs, navigation, and theming.";

		public AboutViewModel(ILogger<AboutViewModel> logger,
			                  IDialogService dialogService,
							  ISettingsService settingsService)
		{
			_logger = logger;
			_dialogService = dialogService;
			_settingsService = settingsService;

			logger.LogInformation("About ViewModel Started...");
		}

		// Commands
		[RelayCommand]
		private async Task SubmitFeedbackAsync()
		{
			if (string.IsNullOrWhiteSpace(FeedbackText))
			{
				await _dialogService.ShowAlertAsync("No Feedback", "Please enter some feedback before submitting.");
				return;
			}

			_logger.LogInformation("Feedback submitted: {Feedback}", FeedbackText);
			await _dialogService.ShowAlertAsync("Thank You!", "Your feedback has been submitted.");
			FeedbackText = string.Empty;
		}

		// Interface Implementations
		public NavigationBlocker? GetNavigationBlocker()
		{
			if (string.IsNullOrWhiteSpace(FeedbackText))
			{
				return null;  // No unsaved work, okay to leave
			}

			return new NavigationBlocker(
				"Unsaved Feedback",
				"You have feedback that hasn't been submitted. Leave anyway?",
				() =>
				{
					FeedbackText = string.Empty;  // Reset on leave
					return Task.CompletedTask;
				}
			);
		}
		Task INavigationAware.OnNavigatedToAsync(NavigationContext context)
		{
			_logger.LogInformation("Navigated to: {PageName}", PageTitle);
			return Task.CompletedTask;
		}
	}
}
