namespace AppBase.Core.Services.Navigation
{
	/// <summary>
	/// Implemented by ViewModels that need to perform cleanup before their page
	/// is removed from the Frame. Called synchronously before content is swapped,
	/// guaranteeing the visual tree is in a clean state before the transition.
	/// </summary>
	public interface INavigationLeaving
	{
		/// <summary>
		/// Called immediately before this page's content is replaced in the Frame.
		/// Use to collapse expanders, dismiss flyouts, or clean up visual state.
		/// </summary>
		void OnNavigatingAway();
	}
}
