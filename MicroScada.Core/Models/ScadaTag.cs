using MicroScada.Core.Constants;
using System;

namespace MicroScada.Core.Models
{
	public class ScadaTag
	{
		public Guid Id { get; init; } = Guid.NewGuid();
		public string Name { get; set; } = string.Empty;
		public TagType TagType { get; set; } = TagType.Analog;
		public string Unit { get; set; } = string.Empty;
		public Guid DeviceId { get; set; }
		public string Description { get; set; } = string.Empty;
	}
}
