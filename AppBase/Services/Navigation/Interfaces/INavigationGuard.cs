namespace AppBase.Services.Navigation.Interfaces
{
	public interface INavigationGuard
	{
		NavigationBlocker? GetNavigationBlocker();
	}
}
