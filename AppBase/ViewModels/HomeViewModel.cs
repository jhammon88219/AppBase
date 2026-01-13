using AppBase.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AppBase.ViewModels
{
	public partial class HomeViewModel : ObservableObject
	{
		private readonly INavigationService _navigationService;

		[ObservableProperty]
		private string _pageTitle = "Navigation System Demo";

		// ListView example with ResetOnNavigate
		[ObservableProperty]
		[property: ResetOnNavigate]
		private string? _selectedItem;

		// String parameter example
		[ObservableProperty]
		private string _stringParameter = "Hello from Home!";

		// Complex object parameter example
		[ObservableProperty]
		private string _complexName = "Sample Item";

		[ObservableProperty]
		private double _complexValue = 42;

		// Back navigation status
		public bool CanGoBack => _navigationService.CanGoBack;

		public int BackStackDepth => _navigationService.BackStackDepth;

		public ObservableCollection<string> Items { get; }

		public INavigationService NavigationService => _navigationService;

		public HomeViewModel(INavigationService navigationService)
		{
			_navigationService = navigationService;

			// Subscribe to navigation events to update back stack info
			_navigationService.Navigated += OnNavigated;

			Items = new ObservableCollection<string>();
			for (int i = 1; i <= 50; i++)
			{
				Items.Add($"Item {i}");
			}
		}

		private void OnNavigated(object? sender, System.EventArgs e)
		{
			OnPropertyChanged(nameof(CanGoBack));
			OnPropertyChanged(nameof(BackStackDepth));
		}

		// Basic Navigation Commands
		[RelayCommand]
		private void NavigateToDetail()
		{
			_navigationService.NavigateTo("ExDetail");
		}

		[RelayCommand]
		private void NavigateToSettings()
		{
			_navigationService.NavigateTo("Settings");
		}

		[RelayCommand]
		private void NavigateToAbout()
		{
			_navigationService.NavigateTo("About");
		}

		// Parameter Passing Commands
		[RelayCommand]
		private void NavigateWithStringParameter()
		{
			if (!string.IsNullOrWhiteSpace(StringParameter))
			{
				_navigationService.NavigateTo("ExDetail", StringParameter);
			}
		}

		[RelayCommand]
		private void NavigateWithComplexParameter()
		{
			var complexObject = new ComplexParameterExample
			{
				Name = ComplexName,
				Value = (int)ComplexValue,
				Timestamp = System.DateTime.Now
			};

			_navigationService.NavigateTo("ExDetail", complexObject);
		}

		// Back Navigation Command
		[RelayCommand]
		private void GoBack()
		{
			if (_navigationService.CanGoBack)
			{
				_navigationService.GoBack();
			}
		}
	}

	// Example complex object for parameter passing
	public class ComplexParameterExample
	{
		public string Name { get; set; } = string.Empty;
		public int Value { get; set; }
		public System.DateTime Timestamp { get; set; }

		public override string ToString()
		{
			return $"{Name} (Value: {Value}, Time: {Timestamp:HH:mm:ss})";
		}
	}
}
