using AppBase.Services.Dialog;
using AppBase.Services.Navigation;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using System;
using System.Threading.Tasks;

namespace AppBase.Tests.Services
{
	[TestClass]
	public class NavigationServiceTests
	{
		private ILogger<NavigationService> _mockLogger;
		private IDialogService _mockDialogService;
		private IServiceProvider _mockServiceProvider;

		[TestInitialize]
		public void TestSetup()
		{
			_mockLogger = Substitute.For<ILogger<NavigationService>>();
			_mockDialogService = Substitute.For<IDialogService>();
			_mockServiceProvider = Substitute.For<IServiceProvider>();
		}

		[TestMethod]
		public void Constructor_DoesNotThrow_WithValidDependencies()
		{
			// Arrange & Act
			NavigationService service = new NavigationService(
				_mockLogger,
				_mockDialogService,
				_mockServiceProvider);

			// Assert
			Assert.IsNotNull(service);
		}
		[TestMethod]
		public void IsInitialized_ReturnsFalse_BeforeInitialize()
		{
			// Arrange
			NavigationService service = new NavigationService(
				_mockLogger,
				_mockDialogService,
				_mockServiceProvider);

			// Act
			bool result = service.IsInitialized;

			// Assert
			Assert.IsFalse(result);
		}
		[TestMethod]
		public void CanNavigateBack_ReturnsFalse_Initially()
		{
			// Arrange
			NavigationService service = new NavigationService(
				_mockLogger,
				_mockDialogService,
				_mockServiceProvider);

			// Act
			bool result = service.CanNavigateBack;

			// Assert
			Assert.IsFalse(result);
		}
		[TestMethod]
		public void CurrentPageKey_ReturnsNull_Initially()
		{
			// Arrange
			NavigationService service = new NavigationService(
				_mockLogger,
				_mockDialogService,
				_mockServiceProvider);

			// Act
			string? result = service.CurrentPageKey;

			// Assert
			Assert.IsNull(result);
		}
		[TestMethod]
		public async Task NavigateToAsync_ThrowsInvalidOperationException_WhenNotInitialized()
		{
			// Arrange
			NavigationService service = new NavigationService(
				_mockLogger,
				_mockDialogService,
				_mockServiceProvider);
			service.RegisterPage("TestPage", typeof(object));

			// Act & Assert
			InvalidOperationException exception = null;
			try
			{
				await service.NavigateToAsync("TestPage");
			}
			catch (InvalidOperationException ex)
			{
				exception = ex;
			}

			Assert.IsNotNull(exception);
		}
		[TestMethod]
		public async Task NavigateToAsync_ReturnsFalse_WhenPageKeyNotRegistered()
		{
			// Arrange
			NavigationService service = new NavigationService(
				_mockLogger,
				_mockDialogService,
				_mockServiceProvider);

			// Act
			bool result = await service.NavigateToAsync("NonExistentPage");

			// Assert
			Assert.IsFalse(result);
		}
		[TestMethod]
		public async Task GoBackAsync_ReturnsFalse_WhenBackStackEmpty()
		{
			// Arrange
			NavigationService service = new NavigationService(
				_mockLogger,
				_mockDialogService,
				_mockServiceProvider);

			// Act
			bool result = await service.GoBackAsync();

			// Assert
			Assert.IsFalse(result);
		}
		[TestMethod]
		public void RegisterPage_ThrowsInvalidOperationException_WhenDuplicateKey()
		{
			// Arrange
			NavigationService service = new NavigationService(
				_mockLogger,
				_mockDialogService,
				_mockServiceProvider);
			service.RegisterPage("TestPage", typeof(object));

			// Act & Assert
			InvalidOperationException exception = null;
			try
			{
				service.RegisterPage("TestPage", typeof(string));
			}
			catch (InvalidOperationException ex)
			{
				exception = ex;
			}

			Assert.IsNotNull(exception);
		}
	}
}
