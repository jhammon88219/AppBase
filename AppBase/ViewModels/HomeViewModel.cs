using CommunityToolkit.Mvvm.ComponentModel;

namespace AppBase.ViewModels
{
	public partial class HomeViewModel : ObservableObject
	{
		[ObservableProperty] private string _pageTitle = "Home";
	}
}
