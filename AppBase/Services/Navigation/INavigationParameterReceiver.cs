namespace AppBase.Services.Navigation
{
	/// <summary>
	/// Interface for pages that can receive navigation parameters.
	/// Pages marked with [NavigationPage(ReceivesParameters = true)] should implement this interface.
	/// </summary>
	public interface INavigationParameterReceiver
	{
		/// <summary>
		/// Called by the NavigationService when the page is navigated to with a parameter.
		/// </summary>
		/// <param name="parameter">The parameter passed during navigation. Can be any type.</param>
		void ReceiveParameters(object? parameter);
	}
}
