using CommunityToolkit.Mvvm.ComponentModel;

namespace AppBase.Services.Settings
{
	/// <summary>
	/// Contains all user-configurable application settings.
	/// </summary>
	public class AppSettings : ObservableObject
	{
		private string _appDisplayName = "AppBase";
		/// <summary>
		/// The display name shown in the app title bar and about page.
		/// </summary>
		public string AppDisplayName
		{
			get => _appDisplayName;
			set => SetProperty(ref _appDisplayName, value);
		}
	}
}