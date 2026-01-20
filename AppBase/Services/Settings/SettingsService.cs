using Microsoft.Extensions.Logging;
using System;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AppBase.Services.Settings
{
	public interface ISettingsService
	{
		/// <summary>
		/// Holds all the app's settings.
		/// </summary>
		AppSettings Settings { get; }
		/// <summary>
		/// Reset all settings to defaults.
		/// </summary>
		/// <returns></returns>
		Task ResetToDefaultsAsync();
	}

	/// <summary>
	/// Manages application settings with JSON persistence, auto-save on change, and debounced writes.
	/// </summary>
	public class SettingsService : ISettingsService
	{
		// Fields
		private readonly ILogger _logger;
		private AppSettings _appSettings;
		private readonly string _settingsFilePath;
		private Timer? _debounceTimer;
		private readonly object _lock = new object();

		// Constructor
		public SettingsService(ILogger<SettingsService> logger)
		{
			_logger = logger;
			_appSettings = new AppSettings();
			_appSettings.PropertyChanged += OnSettingsPropertyChanged;

			string settingsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AppBase", "Settings");
			Directory.CreateDirectory(settingsDirectory);
			_settingsFilePath = Path.Combine(settingsDirectory, "AppSettings.json");

			LoadSettings();

			_logger.LogInformation("SettingsService initialized. Path: {Path}", _settingsFilePath);
		}

		// Public Members (Interface)
		public AppSettings Settings => _appSettings;
		public Task ResetToDefaultsAsync()
		{
			_appSettings = new AppSettings();
			_appSettings.PropertyChanged += OnSettingsPropertyChanged;
			_logger.LogInformation("Settings reset to defaults");
			return SaveAsync();
		}

		// Private Helpers
		private void LoadSettings()
		{
			lock (_lock)
			{
				if (File.Exists(_settingsFilePath))
				{
					string json = File.ReadAllText(_settingsFilePath);
					AppSettings? loaded = JsonSerializer.Deserialize<AppSettings>(json);
					if (loaded != null)
					{
						_appSettings = loaded;
						_appSettings.PropertyChanged += OnSettingsPropertyChanged;

						_logger.LogInformation("Settings loaded from file");
					}
				}
				else
				{
					_logger.LogInformation("No settings file found. Using defaults.");
				}
			}
		}
		private async Task SaveAsync()
		{
			string json = JsonSerializer.Serialize(_appSettings, new JsonSerializerOptions { WriteIndented = true }); // Convert the in-memory AppSettings object (_appSettings) to a JSON string.

			await Task.Run(() => // The UI(Cook A) delegates a task to a background thread (Cook B). 
			{
				lock (_lock) // Cook B(bg thread) takes the key to the freezer(the file AppSettings.json). No other thread can write to that file until Cook B releases the key(_lock).
				{
					File.WriteAllText(_settingsFilePath, json); // Turn the JSON string into a real JSON file and save to disc. This is Cook B's work in the freezer(AppSettings.json).

					_logger.LogInformation("Settings saved to file");
				}
			});
		}
		private void OnSettingsPropertyChanged(object? sender, PropertyChangedEventArgs e)
		{
			_debounceTimer?.Dispose();
			_debounceTimer = new Timer(_ => SaveAsync(), null, 500, Timeout.Infinite);
		}
	}
}
