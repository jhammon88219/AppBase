using Microsoft.UI.Xaml;
using System.Threading.Tasks;

namespace AppBase.Services.Dialog
{
	public interface IDialogService
	{
		/// <summary>
		/// Initialize the dialog service with the required XamlRoot object.
		/// </summary>
		/// <param name="root"></param>
		void Initialize(XamlRoot root);
		/// <summary>
		/// Show a simple dialog with information and an 'OK' button.
		/// </summary>
		/// <param name="title"></param>
		/// <param name="message"></param>
		/// <returns></returns>
		Task ShowAlertAsync(string title, string message);
		/// <summary>
		/// Show a confirmation/yes or no dialog.
		/// </summary>
		/// <param name="title"></param>
		/// <param name="message"></param>
		/// <returns></returns>
		Task<bool> ShowConfirmAsync(string title, string message);
		/// <summary>
		/// Show a dialog with dialog with 3 choices with settable button text.
		/// </summary>
		/// <param name="title"></param>
		/// <param name="message"></param>
		/// <param name="primaryButtonText"></param>
		/// <param name="secondaryButtonText"></param>
		/// <param name="cancelButtonText"></param>
		/// <returns></returns>
		Task<DialogResult> ShowChoiceAsync(string title, string message, string primaryButtonText, string secondaryButtonText, string cancelButtonText);
	}
}
