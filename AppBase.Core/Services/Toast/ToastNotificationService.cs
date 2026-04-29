using Microsoft.Extensions.Logging;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;
using System;

namespace AppBase.Core.Services.Toast
{
    /// <summary>
    /// Implements native Windows toast notifications using the Windows App SDK.
    /// </summary>
    public class ToastNotificationService : IToastNotificationService
    {
        private readonly ILogger<ToastNotificationService> _logger;

        public ToastNotificationService(ILogger<ToastNotificationService> logger)
        {
            _logger = logger;
            _logger.LogInformation("ToastNotificationService Initialized.");
        }

        public void ShowToast(string title, string message)
        {
            try
            {
                var toast = new AppNotificationBuilder()
                    .AddText(title)
                    .AddText(message)
                    .BuildNotification();

                AppNotificationManager.Default.Show(toast);
                _logger.LogInformation("Displayed toast: {Title}", title);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to display toast notification: {Title}", title);
            }
        }
        public void ShowErrorToast(string title, string message)
        {
            try
            {
                // Note: The Scenario argument can be used to change the toast behavior (e.g. Alarm, IncomingCall)
                // We'll just build a normal one but log it as an error.
                var toast = new AppNotificationBuilder()
                    .AddText("❌ " + title)
                    .AddText(message)
                    .BuildNotification();

                AppNotificationManager.Default.Show(toast);
                _logger.LogWarning("Displayed error toast: {Title}", title);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to display error toast notification: {Title}", title);
            }
        }
    }
}
