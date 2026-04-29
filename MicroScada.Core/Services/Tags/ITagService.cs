using MicroScada.Core.Models;
using System;
using System.Collections.Generic;

namespace MicroScada.Core.Services.Tags
{
	public interface ITagService
	{
		IReadOnlyList<ScadaTag> Tags { get; }
		void RegisterTag(ScadaTag tag);
		ScadaTag? GetTagByName(string name);
		TagReading? GetLatestReading(Guid tagId);
		IReadOnlyList<TagReading> GetReadings(Guid tagId);

		event EventHandler<TagReading>? TagUpdated;
	}
}
