using Microsoft.Extensions.Logging;
using MicroScada.Core.Models;
using MicroScada.Core.Services.Connection;
using System;
using System.Collections.Generic;

namespace MicroScada.Core.Services.Tags
{
	public class TagService : ITagService
	{
		private const int MaxReadingsPerTag = 100;
		private readonly ILogger<TagService> _logger;
		private readonly IConnectionService _connectionService;

		private readonly Dictionary<string, ScadaTag> _tagsByName = new();
		private readonly Dictionary<Guid, Queue<TagReading>> _readings = new();
		private readonly List<ScadaTag> _tagList = new();

		public IReadOnlyList<ScadaTag> Tags => _tagList.AsReadOnly();

		public event EventHandler<TagReading>? TagUpdated;

		public TagService(ILogger<TagService> logger, IConnectionService connectionService)
		{
			_logger = logger;
			_connectionService = connectionService;
			_connectionService.TagValueReceived += OnTagValueReceived;
		}

		public void RegisterTag(ScadaTag tag)
		{
			string key = tag.Name.ToUpperInvariant();
			if (_tagsByName.ContainsKey(key))
			{
				_logger.LogWarning("Tag '{Name}' is already registered.", tag.Name);
				return;
			}
			_tagsByName[key] = tag;
			_tagList.Add(tag);
			_readings[tag.Id] = new Queue<TagReading>();
			_logger.LogDebug("Registered tag: {Name}", tag.Name);
		}

		public ScadaTag? GetTagByName(string name)
			=> _tagsByName.TryGetValue(name.ToUpperInvariant(), out ScadaTag? tag) ? tag : null;

		public TagReading? GetLatestReading(Guid tagId)
		{
			if (!_readings.TryGetValue(tagId, out Queue<TagReading>? q) || q.Count == 0)
				return null;
			TagReading[] arr = q.ToArray();
			return arr[^1];
		}

		public IReadOnlyList<TagReading> GetReadings(Guid tagId)
			=> _readings.TryGetValue(tagId, out Queue<TagReading>? q)
			   ? q.ToArray()
			   : Array.Empty<TagReading>();

		private void OnTagValueReceived(object? sender, (string TagName, string Value) e)
		{
			ScadaTag? tag = GetTagByName(e.TagName);
			if (tag == null)
			{
				tag = new ScadaTag { Name = e.TagName };
				RegisterTag(tag);
				_logger.LogInformation("Auto-registered unknown tag: {Name}", e.TagName);
			}

			TagReading reading = new() { TagId = tag.Id, Value = e.Value };
			Queue<TagReading> queue = _readings[tag.Id];
			queue.Enqueue(reading);
			if (queue.Count > MaxReadingsPerTag)
				queue.Dequeue();

			TagUpdated?.Invoke(this, reading);
		}
	}
}
