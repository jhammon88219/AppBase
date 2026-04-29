using System;

namespace AppBase.Core.Services.Toast
{
    /// <summary>
    /// Provides an interface for displaying native Windows toast notifications.
    /// </summary>
    public interface IToastNotificationService
    {
        /// <summary>
        /// Displays a simple text toast notification.
        /// </summary>
        /// <param name="title">The bolded title of the toast.</param>
        /// <param name="message">The body text of the toast.</param>
        void ShowToast(string title, string message);

        /// <summary>
        /// Displays an error-themed toast notification.
        /// </summary>
        /// <param name="title">The bolded title of the toast.</param>
        /// <param name="message">The body text of the toast.</param>
        void ShowErrorToast(string title, string message);
    }
}
