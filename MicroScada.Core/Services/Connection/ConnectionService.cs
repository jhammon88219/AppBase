using Microsoft.Extensions.Logging;
using MicroScada.Core.Models;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Text;
using System.Threading.Tasks;

namespace MicroScada.Core.Services.Connection
{
	public class ConnectionService : IConnectionService, IDisposable
	{
		private readonly ILogger<ConnectionService> _logger;
		private SerialPort? _port;
		private readonly StringBuilder _lineBuffer = new();
		private ConnectionState _connectionState = ConnectionState.Disconnected;

		public bool IsConnected => _connectionState == ConnectionState.Connected;
		public ConnectionState ConnectionState => _connectionState;

		public event EventHandler<(string TagName, string Value)>? TagValueReceived;
		public event EventHandler<ConnectionState>? ConnectionStateChanged;

		public ConnectionService(ILogger<ConnectionService> logger)
		{
			_logger = logger;
		}

		public IReadOnlyList<string> GetAvailablePorts()
			=> SerialPort.GetPortNames();

		public async Task ConnectAsync(ScadaDevice device)
		{
			if (IsConnected)
				await DisconnectAsync();

			SetState(ConnectionState.Connecting);
			try
			{
				_port = new SerialPort(device.PortName, device.BaudRate)
				{
					NewLine = "\n",
					ReadTimeout = 500,
					WriteTimeout = 500
				};
				_port.DataReceived += OnDataReceived;
				_port.Open();
				SetState(ConnectionState.Connected);
				_logger.LogInformation("Connected to {PortName} at {BaudRate}bps.", device.PortName, device.BaudRate);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to connect to {PortName}.", device.PortName);
				SetState(ConnectionState.Error);
				_port?.Dispose();
				_port = null;
			}
		}

		public Task DisconnectAsync()
		{
			if (_port != null)
			{
				_port.DataReceived -= OnDataReceived;
				if (_port.IsOpen) _port.Close();
				_port.Dispose();
				_port = null;
			}
			_lineBuffer.Clear();
			SetState(ConnectionState.Disconnected);
			_logger.LogInformation("Disconnected.");
			return Task.CompletedTask;
		}

		private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			try
			{
				if (_port == null || !_port.IsOpen) return;
				string incoming = _port.ReadExisting();
				_lineBuffer.Append(incoming);

				string buffered = _lineBuffer.ToString();
				int newlineIdx;
				while ((newlineIdx = buffered.IndexOf('\n')) >= 0)
				{
					string line = buffered[..newlineIdx].TrimEnd('\r');
					buffered = buffered[(newlineIdx + 1)..];
					ParseLine(line);
				}
				_lineBuffer.Clear();
				_lineBuffer.Append(buffered);
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Error reading serial data.");
			}
		}

		private void ParseLine(string line)
		{
			int colonIdx = line.IndexOf(':');
			if (colonIdx <= 0) return;

			string tagName = line[..colonIdx].Trim();
			string value = line[(colonIdx + 1)..].Trim();

			if (string.IsNullOrEmpty(tagName)) return;
			TagValueReceived?.Invoke(this, (tagName, value));
			_logger.LogDebug("Tag received: {TagName} = {Value}", tagName, value);
		}

		private void SetState(ConnectionState state)
		{
			_connectionState = state;
			ConnectionStateChanged?.Invoke(this, state);
		}

		public void Dispose()
		{
			_port?.Dispose();
		}
	}
}
