using AppBase.Core.Services.Theme;
using AppBase.Services.Settings;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppBase.ViewModels
{
	public partial class SettingsViewModel : ObservableObject
	{
		private readonly ISettingsService _settingsService;
		private readonly IThemeService _themeService;

		public SettingsViewModel(ISettingsService settingsService, IThemeService themeService)
		{
			_settingsService = settingsService;
			_themeService = themeService;
		}
	}
}
