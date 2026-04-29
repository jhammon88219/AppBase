using System;

namespace MicroScada.Core.Models
{
	public class ScadaDevice
	{
		public Guid Id { get; init; } = Guid.NewGuid();
		public string Name { get; set; } = string.Empty;
		public string PortName { get; set; } = string.Empty;
		public int BaudRate { get; set; } = 9600;
		public ConnectionState ConnectionState { get; set; } = ConnectionState.Disconnected;
	}

	public enum ConnectionState
	{
		Disconnected,
		Connecting,
		Connected,
		Error
	}
}
