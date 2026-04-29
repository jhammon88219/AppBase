using AppBase.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Dispatching;
using MicroScada.Core.Models;
using MicroScada.Core.Services.Tags;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace MicroScada.Core.ViewModels
{
	public partial class MonitorViewModel : ObservableObject, INavigationAware
	{
		private readonly ILogger<MonitorViewModel> _logger;
		private readonly ITagService _tagService;
		private DispatcherQueue? _dispatcherQueue;

		[ObservableProperty] private string _pageTitle = "Live Monitor";

		public ObservableCollection<TagReadingRow> LiveReadings { get; } = new();

		public MonitorViewModel(ILogger<MonitorViewModel> logger, ITagService tagService)
		{
			_logger = logger;
			_tagService = tagService;
			_tagService.TagUpdated += OnTagUpdated;
		}

		public void SetDispatcherQueue(DispatcherQueue dispatcherQueue)
			=> _dispatcherQueue = dispatcherQueue;

		public Task OnNavigatedToAsync(NavigationContext context)
		{
			LiveReadings.Clear();
			foreach (ScadaTag tag in _tagService.Tags)
			{
				TagReading? latest = _tagService.GetLatestReading(tag.Id);
				LiveReadings.Add(new TagReadingRow(tag, latest));
			}
			return Task.CompletedTask;
		}

		private void OnTagUpdated(object? sender, TagReading reading)
		{
			void Update()
			{
				ScadaTag? tag = null;
				foreach (ScadaTag t in _tagService.Tags)
				{
					if (t.Id == reading.TagId) { tag = t; break; }
				}
				if (tag == null) return;

				for (int i = 0; i < LiveReadings.Count; i++)
				{
					if (LiveReadings[i].TagId == reading.TagId)
					{
						LiveReadings[i] = new TagReadingRow(tag, reading);
						return;
					}
				}
				LiveReadings.Add(new TagReadingRow(tag, reading));
			}

			if (_dispatcherQueue != null)
				_dispatcherQueue.TryEnqueue(Update);
			else
				Update();
		}
	}

	public class TagReadingRow
	{
		public Guid TagId { get; }
		public string Name { get; }
		public string Value { get; }
		public string Unit { get; }
		public string TagTypeName { get; }
		public DateTime Timestamp { get; }

		public TagReadingRow(ScadaTag tag, TagReading? reading)
		{
			TagId = tag.Id;
			Name = tag.Name;
			Value = reading?.Value ?? "—";
			Unit = tag.Unit;
			TagTypeName = tag.TagType.ToString();
			Timestamp = reading?.Timestamp ?? DateTime.MinValue;
		}
	}
}
