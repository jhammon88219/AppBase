using System.Threading.Tasks;

namespace AppBase.Services.Navigation.Interfaces
{
	public interface INavigationAware
	{
		/// <summary>
		/// Gets fired when a Page is navigated to.
		/// </summary>
		/// <param name="context"></param>
		/// <returns></returns>
		Task OnNavigatedToAsync(NavigationContext context);
	}
}
