using AppBase.Services.Navigation;
using AppBase.Core.Services.Toast;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace AppBase.Core.ViewModels
{
	public partial class ControlDemoViewModel : ObservableObject, INavigationAware, INavigationGuard
	{
		// Private Fields
		private readonly ILogger<ControlDemoViewModel> _logger;
		private readonly IToastNotificationService _toastService;
		private readonly AppBase.Core.Services.Windowing.IWindowManagerService _windowManagerService;

		// Observable Properties
		/// Selection State
		[ObservableProperty] private bool _isToggleSwitchOn = true;
		[ObservableProperty] private bool _isCheckBoxChecked = true;
		[ObservableProperty] private bool _isRadioOneSelected = true;
		[ObservableProperty] private bool _isToggleButtonChecked = false;
		/// Slider / Rating
		[ObservableProperty] private double _sliderValue = 60;
		[ObservableProperty] private double _ratingValue = 3;
		/// Text Input
		[ObservableProperty] private string _textBoxText = string.Empty;
		[ObservableProperty] private int _selectedComboIndex = 0;
		[ObservableProperty] private double _numberBoxValue = 42;
		/// Progress
		[ObservableProperty] private double _progressValue = 65;
		[ObservableProperty] private bool _isProgressIndeterminate = false;
		/// Expander
		[ObservableProperty] private bool _isExpanderOpen = true;

		// Observable Collections
		/// Collections
		public ObservableCollection<string> ComboItems { get; } = new()
		{
			"Option Alpha",
			"Option Beta",
			"Option Gamma",
			"Option Delta"
		};

		// Constructor
		public ControlDemoViewModel(ILogger<ControlDemoViewModel> logger, IToastNotificationService toastService, AppBase.Core.Services.Windowing.IWindowManagerService windowManagerService)
		{
			_logger = logger;
			_toastService = toastService;
			_windowManagerService = windowManagerService;
			_logger.LogInformation("ControlDemoViewModel constructed.");
		}

		// Commands
		[RelayCommand] private void ToggleProgress()
		{
			IsProgressIndeterminate = !IsProgressIndeterminate;
		}

		[RelayCommand] private void ShowTestToast()
		{
			_toastService.ShowToast("Hello WinUI 3", "This is a native Windows Toast Notification triggered from a ViewModel.");
		}

		[RelayCommand] private void OpenSecondaryWindow()
		{
			_windowManagerService.OpenWindow(AppBase.Constants.PageKeys.Settings, null, "Settings (Secondary)");
		}

		// Navigation
		/// INavigationAware
		public Task OnNavigatedToAsync(NavigationContext context)
		{
			_logger.LogDebug("Navigated to ControlDemo.");
			return Task.CompletedTask;
		}
		/// INavigationGuard
		public NavigationBlocker? GetNavigationBlocker()
		{
			return null;
		}
	}
}
