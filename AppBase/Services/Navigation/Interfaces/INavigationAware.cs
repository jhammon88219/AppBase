using System.Threading.Tasks;

namespace AppBase.Services.Navigation.Interfaces
{
	public interface INavigationAware
	{
		Task OnNavigatedToAsync(NavigationContext context);
	}
}
