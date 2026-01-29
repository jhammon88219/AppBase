using AppBase.Services.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AppBase.Tests.Services
{
	[TestClass]
	public class SettingsServiceTests
	{
		[TestInitialize]
		public void TestSetup()
		{
			// Delete any existing settings file before each test
			string settingsPath = Path.Combine(
				Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
				"AppBase",
				"Settings",
				"AppSettings.json");

			if (File.Exists(settingsPath))
			{
				File.Delete(settingsPath);
			}
		}

		[TestMethod]
		public void Settings_ReturnsDefaultAppSettings_WhenNoFileExists()
		{
			// Arrange
			ILogger<SettingsService> mockLogger = Substitute.For<ILogger<SettingsService>>();

			// Act
			SettingsService service = new SettingsService(mockLogger);

			// Assert
			Assert.IsNotNull(service.Settings);
			Assert.AreEqual("AppBase", service.Settings.AppDisplayName);
		}
		[TestMethod]
		public void Settings_IsNotNull_AfterConstruction()
		{
			// Arrange
			ILogger<SettingsService> mockLogger = Substitute.For<ILogger<SettingsService>>();

			// Act
			SettingsService service = new SettingsService(mockLogger);

			// Assert
			Assert.IsNotNull(service.Settings);
		}
		[TestMethod]
		public async Task ResetToDefaultsAsync_RestoresDefaultValues()
		{
			// Arrange
			ILogger<SettingsService> mockLogger = Substitute.For<ILogger<SettingsService>>();
			SettingsService service = new SettingsService(mockLogger);

			// Change a setting
			service.Settings.AppDisplayName = "Modified Name";

			// Act
			await service.ResetToDefaultsAsync();

			// Assert
			Assert.AreEqual("AppBase", service.Settings.AppDisplayName);
		}
		[TestMethod]
		public async Task Settings_PersistsToFile_WhenPropertyChanges()
		{
			// Arrange
			ILogger<SettingsService> mockLogger = Substitute.For<ILogger<SettingsService>>();
			SettingsService service = new SettingsService(mockLogger);

			// Act - Change a setting (triggers debounced save)
			service.Settings.AppDisplayName = "TestApp";

			// Wait for debounce timer (500ms) + buffer
			await Task.Delay(700);

			// Create a new service instance to load from file
			SettingsService service2 = new SettingsService(mockLogger);

			// Assert - New instance should have loaded the saved value
			Assert.AreEqual("TestApp", service2.Settings.AppDisplayName);
		}
		[TestMethod]
		public void Settings_ReturnsDefaults_WhenFileIsCorrupted()
		{
			// Arrange
			string settingsDirectory = Path.Combine(
				Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
				"AppBase",
				"Settings");

			Directory.CreateDirectory(settingsDirectory);
			string settingsPath = Path.Combine(settingsDirectory, "AppSettings.json");

			// Write invalid JSON to the file
			File.WriteAllText(settingsPath, "{ this is not valid json !!!");

			ILogger<SettingsService> mockLogger = Substitute.For<ILogger<SettingsService>>();

			// Act
			SettingsService service = new SettingsService(mockLogger);

			// Assert - Should fall back to defaults, not crash
			Assert.IsNotNull(service.Settings);
			Assert.AreEqual("AppBase", service.Settings.AppDisplayName);
		}
	}
}
