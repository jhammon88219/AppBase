using CommunityToolkit.Mvvm.ComponentModel;

namespace AppBase.ViewModels
{
	public partial class AboutViewModel : ObservableObject
	{
		[ObservableProperty] private string _pageTitle = "About";
	}
}
