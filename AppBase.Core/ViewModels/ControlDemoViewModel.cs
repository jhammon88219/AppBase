using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;

namespace AppBase.Core.ViewModels
{
	public partial class ControlDemoViewModel : ObservableObject
	{
		// Selection State
		[ObservableProperty] private bool _isToggleSwitchOn = true;
		[ObservableProperty] private bool _isCheckBoxChecked = true;
		[ObservableProperty] private bool _isRadioOneSelected = true;
		[ObservableProperty] private bool _isToggleButtonChecked = false;

		// Slider / Rating
		[ObservableProperty] private double _sliderValue = 60;
		[ObservableProperty] private double _ratingValue = 3;

		// Text Input
		[ObservableProperty] private string _textBoxText = string.Empty;
		[ObservableProperty] private int _selectedComboIndex = 0;
		[ObservableProperty] private double _numberBoxValue = 42;

		// Progress
		[ObservableProperty] private double _progressValue = 65;
		[ObservableProperty] private bool _isProgressIndeterminate = false;

		// Expander
		[ObservableProperty] private bool _isExpanderOpen = true;

		// Collections
		public ObservableCollection<string> ComboItems { get; } = new()
		{
			"Option Alpha",
			"Option Beta",
			"Option Gamma",
			"Option Delta"
		};

		// Constructor
		public ControlDemoViewModel(ILogger<ControlDemoViewModel> logger)
		{
			logger.LogInformation("ControlDemoViewModel constructed.");
		}

		// Commands
		[RelayCommand]
		private void ToggleProgress()
		{
			IsProgressIndeterminate = !IsProgressIndeterminate;
		}
	}
}
