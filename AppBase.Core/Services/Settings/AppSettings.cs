using CommunityToolkit.Mvvm.ComponentModel;

namespace AppBase.Services.Settings
{
	public class AppSettings : ObservableObject
	{
		private string _appDisplayName = "AppBase";
		public string AppDisplayName
		{
			get => _appDisplayName;
			set => SetProperty(ref _appDisplayName, value);
		}
	}
}
// Move to Constants???