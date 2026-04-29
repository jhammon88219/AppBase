using System;

namespace MicroScada.Core.Models
{
	public class TagReading
	{
		public Guid TagId { get; init; }
		public string Value { get; init; } = string.Empty;
		public DateTime Timestamp { get; init; } = DateTime.UtcNow;
	}
}
