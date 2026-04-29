using AppBase.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Dispatching;
using MicroScada.Core.Models;
using MicroScada.Core.Services.Connection;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace MicroScada.Core.ViewModels
{
	public partial class DeviceManagerViewModel : ObservableObject, INavigationAware
	{
		private readonly ILogger<DeviceManagerViewModel> _logger;
		private readonly IConnectionService _connectionService;
		private DispatcherQueue? _dispatcherQueue;

		[ObservableProperty] private string _pageTitle = "Device Manager";
		[ObservableProperty] private string _selectedPort = string.Empty;
		[ObservableProperty] private int _baudRate = 9600;
		[ObservableProperty] private string _deviceName = "My Arduino";
		[ObservableProperty] private ConnectionState _connectionState = ConnectionState.Disconnected;
		[ObservableProperty] private string _statusMessage = "Disconnected";

		public ObservableCollection<string> AvailablePorts { get; } = new();
		public ObservableCollection<int> BaudRates { get; } = new() { 9600, 19200, 38400, 57600, 115200 };

		public DeviceManagerViewModel(
			ILogger<DeviceManagerViewModel> logger,
			IConnectionService connectionService)
		{
			_logger = logger;
			_connectionService = connectionService;
			_connectionService.ConnectionStateChanged += OnConnectionStateChanged;
		}

		public void SetDispatcherQueue(DispatcherQueue dispatcherQueue)
			=> _dispatcherQueue = dispatcherQueue;

		public Task OnNavigatedToAsync(NavigationContext context)
		{
			RefreshPorts();
			return Task.CompletedTask;
		}

		[RelayCommand]
		private void RefreshPorts()
		{
			AvailablePorts.Clear();
			foreach (string port in _connectionService.GetAvailablePorts())
				AvailablePorts.Add(port);

			if (AvailablePorts.Count > 0 && string.IsNullOrEmpty(SelectedPort))
				SelectedPort = AvailablePorts[0];

			_logger.LogDebug("Refreshed port list. {Count} ports found.", AvailablePorts.Count);
		}

		[RelayCommand(CanExecute = nameof(CanConnect))]
		private async Task ConnectAsync()
		{
			if (string.IsNullOrEmpty(SelectedPort)) return;

			ScadaDevice device = new()
			{
				Name = DeviceName,
				PortName = SelectedPort,
				BaudRate = BaudRate
			};
			await _connectionService.ConnectAsync(device);
		}

		[RelayCommand(CanExecute = nameof(CanDisconnect))]
		private async Task DisconnectAsync()
		{
			await _connectionService.DisconnectAsync();
		}

		private bool CanConnect()
			=> ConnectionState == ConnectionState.Disconnected
			   || ConnectionState == ConnectionState.Error;

		private bool CanDisconnect()
			=> ConnectionState == ConnectionState.Connected
			   || ConnectionState == ConnectionState.Connecting;

		private void OnConnectionStateChanged(object? sender, ConnectionState state)
		{
			void Update()
			{
				ConnectionState = state;
				StatusMessage = state switch
				{
					ConnectionState.Connected    => $"Connected to {SelectedPort}",
					ConnectionState.Connecting   => $"Connecting to {SelectedPort}...",
					ConnectionState.Disconnected => "Disconnected",
					ConnectionState.Error        => "Connection error — check port and baud rate",
					_                            => string.Empty
				};
				ConnectCommand.NotifyCanExecuteChanged();
				DisconnectCommand.NotifyCanExecuteChanged();
			}

			if (_dispatcherQueue != null)
				_dispatcherQueue.TryEnqueue(Update);
			else
				Update();
		}
	}
}
