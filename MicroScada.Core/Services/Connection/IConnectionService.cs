using MicroScada.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MicroScada.Core.Services.Connection
{
	public interface IConnectionService
	{
		bool IsConnected { get; }
		ConnectionState ConnectionState { get; }

		IReadOnlyList<string> GetAvailablePorts();
		Task ConnectAsync(ScadaDevice device);
		Task DisconnectAsync();

		event EventHandler<(string TagName, string Value)>? TagValueReceived;
		event EventHandler<ConnectionState>? ConnectionStateChanged;
	}
}
