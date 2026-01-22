namespace AppBase.Services.Navigation.Interfaces
{
	public interface INavigationGuard
	{
		/// <summary>
		/// Gets fired when a Page is navigated from.
		/// </summary>
		/// <returns></returns>
		NavigationBlocker? GetNavigationBlocker();
	}
}
