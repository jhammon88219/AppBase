using AppBase.Services.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using System.Threading.Tasks;

namespace AppBase.Tests
{
	[TestClass]
	public class SettingsServiceTests
	{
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
	}
}
