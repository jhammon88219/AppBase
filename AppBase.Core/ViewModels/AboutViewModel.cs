using AppBase.Core.Constants;
using AppBase.Services.Dialog;
using AppBase.Services.Settings;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;

namespace AppBase.ViewModels
{
	public partial class AboutViewModel : ObservableObject
	{
		private	readonly ILogger _logger;
		private readonly IDialogService _dialogService;
		private readonly ISettingsService _settingsService;

		public string AppName => AppIdentity.AppName;
		public string AppDescription => AppIdentity.AppDescription;
		public string Version => AppIdentity.Version;
		public string Copyright => AppIdentity.Copyright;

		// Constructor
		public AboutViewModel(ILogger<AboutViewModel> logger,
			                  IDialogService dialogService,
							  ISettingsService settingsService)
		{
			_logger = logger;
			_dialogService = dialogService;
			_settingsService = settingsService;

			logger.LogInformation("About ViewModel Loaded...");
		}
	}
}
