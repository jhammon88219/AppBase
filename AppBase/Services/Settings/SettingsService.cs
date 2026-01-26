using AppBase.Constants;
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

			string settingsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),AppConstants.AppName,"Settings");

			Directory.CreateDirectory(settingsDirectory);
			_settingsFilePath = Path.Combine(settingsDirectory, "AppSettings.json");

			LoadSettings();

			_logger.LogInformation("SettingsService initialized. Path: {Path}", _settingsFilePath);
		}

		// Public Members (Interface)
		/// <summary>
		/// Holds all the app's settings.
		/// </summary>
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
				if (!File.Exists(_settingsFilePath))
				{
					_logger.LogInformation("No settings file found. Using defaults.");
					return;
				}

				try
				{
					string json = File.ReadAllText(_settingsFilePath);
					AppSettings? loaded = JsonSerializer.Deserialize<AppSettings>(json);

					if (loaded != null)
					{
						_appSettings = loaded;
						_appSettings.PropertyChanged += OnSettingsPropertyChanged;
						_logger.LogInformation("Settings loaded from file.");
					}
				}
				catch (JsonException ex)
				{
					_logger.LogWarning(ex, "Settings file corrupted. Using defaults.");
				}
				catch (IOException ex)
				{
					_logger.LogWarning(ex, "Could not read settings file. Using defaults.");
				}
			}
		}
		private async Task SaveAsync()
		{
			try
			{
				string json = JsonSerializer.Serialize(_appSettings, new JsonSerializerOptions { WriteIndented = true });

				await Task.Run(() =>
				{
					lock (_lock)
					{
						File.WriteAllText(_settingsFilePath, json);
						_logger.LogInformation("Settings saved to file.");
					}
				});
			}
			catch (IOException ex)
			{
				_logger.LogError(ex, "Failed to save settings to file.");
			}
			catch (JsonException ex)
			{
				_logger.LogError(ex, "Failed to serialize settings.");
			}
		}
		private void OnSettingsPropertyChanged(object? sender, PropertyChangedEventArgs e)
		{
			_debounceTimer?.Dispose();
			_debounceTimer = new Timer(_ => SaveAsync(), null, 500, Timeout.Infinite);
		}
	}
}
