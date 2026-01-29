using AppBase.Services.Dialog;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using System;
using System.Threading.Tasks;

namespace AppBase.Tests.Services
{
	[TestClass]
	public class DialogServiceTests
	{
		[TestMethod]
		public void Constructor_DoesNotThrow_WithValidLogger()
		{
			// Arrange
			ILogger<DialogService> mockLogger = Substitute.For<ILogger<DialogService>>();

			// Act
			DialogService service = new DialogService(mockLogger);

			// Assert
			Assert.IsNotNull(service);
		}
		[TestMethod]
		public void IsInitialized_ReturnsFalse_BeforeInitialize()
		{
			// Arrange
			ILogger<DialogService> mockLogger = Substitute.For<ILogger<DialogService>>();
			DialogService service = new DialogService(mockLogger);

			// Act
			bool result = service.IsInitialized;

			// Assert
			Assert.IsFalse(result);
		}
		[TestMethod]
		public async Task ShowAlertAsync_ThrowsInvalidOperationException_WhenNotInitialized()
		{
			// Arrange
			ILogger<DialogService> mockLogger = Substitute.For<ILogger<DialogService>>();
			DialogService service = new DialogService(mockLogger);

			// Act & Assert
			InvalidOperationException exception = null;
			try
			{
				await service.ShowAlertAsync("Title", "Message");
			}
			catch (InvalidOperationException ex)
			{
				exception = ex;
			}

			Assert.IsNotNull(exception);
		}
		[TestMethod]
		public async Task ShowConfirmAsync_ThrowsInvalidOperationException_WhenNotInitialized()
		{
			// Arrange
			ILogger<DialogService> mockLogger = Substitute.For<ILogger<DialogService>>();
			DialogService service = new DialogService(mockLogger);

			// Act & Assert
			InvalidOperationException exception = null;
			try
			{
				await service.ShowConfirmAsync("Title", "Message");
			}
			catch (InvalidOperationException ex)
			{
				exception = ex;
			}

			Assert.IsNotNull(exception);
		}
		[TestMethod]
		public async Task ShowChoiceAsync_ThrowsInvalidOperationException_WhenNotInitialized()
		{
			// Arrange
			ILogger<DialogService> mockLogger = Substitute.For<ILogger<DialogService>>();
			DialogService service = new DialogService(mockLogger);

			// Act & Assert
			InvalidOperationException exception = null;
			try
			{
				await service.ShowChoiceAsync("Title", "Message", "Yes", "No", "Cancel");
			}
			catch (InvalidOperationException ex)
			{
				exception = ex;
			}

			Assert.IsNotNull(exception);
		}
	}
}
