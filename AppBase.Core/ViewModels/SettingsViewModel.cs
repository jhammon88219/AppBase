using CommunityToolkit.Mvvm.ComponentModel;

namespace AppBase.ViewModels
{
	public partial class SettingsViewModel : ObservableObject
	{
		[ObservableProperty] private string _pageTitle = "Settings";
	}
}
