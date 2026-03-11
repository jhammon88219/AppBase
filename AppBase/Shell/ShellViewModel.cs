using AppBase.Core.Constants;
using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace AppBase.Shell
{
	public partial class ShellViewModel : ObservableObject
	{
		public string AppName => AppIdentity.AppName;
		public string Version => AppIdentity.Version;
		public string GitHubUrl => AppIdentity.GitHubUrl;
		public Uri GitHubUri => new Uri(AppIdentity.GitHubUrl);

		public ShellViewModel()
		{
			
		}
	}
}
