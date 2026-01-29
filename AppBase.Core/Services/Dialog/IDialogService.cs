using Microsoft.UI.Xaml;
using System.Threading.Tasks;

namespace AppBase.Services.Dialog
{
	public interface IDialogService
	{
		/// <summary>
		/// Initializes the dialog service with the required XamlRoot.
		/// </summary>
		/// <param name="root">The XamlRoot from the main window, required for displaying dialogs.</param>
		void Initialize(XamlRoot root);
		/// <summary>
		/// Gets whether the service has been initialized with a XamlRoot.
		/// </summary>
		bool IsInitialized { get; }
		/// <summary>
		/// Shows a simple alert dialog with an OK button.
		/// </summary>
		/// <param name="title">The dialog title.</param>
		/// <param name="message">The message to display.</param>
		/// <returns>A task that completes when the dialog is dismissed.</returns>
		Task ShowAlertAsync(string title, string message);
		/// <summary>
		/// Shows a confirmation dialog with Yes and No buttons.
		/// </summary>
		/// <param name="title">The dialog title.</param>
		/// <param name="message">The message to display.</param>
		/// <returns>True if the user clicked Yes; false if No.</returns>
		Task<bool> ShowConfirmAsync(string title, string message);
		/// <summary>
		/// Shows a dialog with three customizable button choices.
		/// </summary>
		/// <param name="title">The dialog title.</param>
		/// <param name="message">The message to display.</param>
		/// <param name="primaryButtonText">Text for the primary button.</param>
		/// <param name="secondaryButtonText">Text for the secondary button.</param>
		/// <param name="cancelButtonText">Text for the cancel button.</param>
		/// <returns>The user's choice as a <see cref="DialogResult"/>.</returns>
		Task<DialogResult> ShowChoiceAsync(string title, string message, string primaryButtonText, string secondaryButtonText, string cancelButtonText);
	}
}
