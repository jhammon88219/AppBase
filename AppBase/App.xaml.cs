using AppBase.Constants;
using AppBase.Core.Constants;
using AppBase.Core.Services.Theme;
using AppBase.Pages;
using AppBase.Services.Dialog;
using AppBase.Services.Navigation;
using AppBase.Services.Settings;
using AppBase.Shell;
using AppBase.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Serilog;
using System;
using System.IO;

namespace AppBase
{
    public partial class App : Application
    {
        private Window? _shellWindow;

		/// <summary>
		/// The application's dependency injection service provider.
		/// </summary>
		public IServiceProvider Services { get; }

		// Constructor
		public App()
        {
			InitializeComponent();

			ConfigureLogging();
			Services = ConfigureServices();

			Log.Information("Application started");
		}

		// Service Provider
		private static IServiceProvider ConfigureServices()
		{
			ServiceCollection services = new ServiceCollection();

			// Logging
			services.AddLogging(builder =>
			{
				builder.AddSerilog(dispose: true);
			});

			// Services
			services.AddSingleton<ISettingsService, SettingsService>();
			services.AddSingleton<IDialogService, DialogService>();
			services.AddSingleton<INavigationService, NavigationService>();
			services.AddSingleton<INativeThemeService, NativeThemeService>();

			// ViewModels
			services.AddSingleton<HomeViewModel>();
			services.AddSingleton<SettingsViewModel>();
			services.AddSingleton<ShellViewModel>();

			// Window
			services.AddSingleton<ShellWindow>();

			// Pages
			services.AddTransient<HomePage>();
			services.AddTransient<SettingsPage>();

			return services.BuildServiceProvider();
		}

		// App State
		protected override void OnLaunched(LaunchActivatedEventArgs args)
		{
			// Register pages before creating the shell - Put in Helper method????
			INavigationService navigationService = Services.GetRequiredService<INavigationService>();
			navigationService.RegisterPage(PageKeys.Home, typeof(HomePage));
			navigationService.RegisterPage(PageKeys.Settings, typeof(SettingsPage));

			_shellWindow = Services.GetRequiredService<ShellWindow>();
			_shellWindow.Activate();
		}

		// Logging Configuration
		/// <summary>
		/// Configures Serilog as the logging provider.
		/// Logs go to VS Debug output and to rolling daily files in LocalAppData.
		/// Writes to the log file are done async to prevent UI hang.
		/// </summary>
		private static void ConfigureLogging()
		{
			string logDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),AppIdentity.AppName,"Logs");
			Directory.CreateDirectory(logDirectory);

			string logPath = Path.Combine(logDirectory, "log-.txt");
			Log.Logger = new LoggerConfiguration()
				.MinimumLevel.Debug()
				.WriteTo.Debug()
				.WriteTo.Async(a => a.File(path: logPath,
										   rollingInterval: RollingInterval.Day,
										   retainedFileCountLimit: 7,
										   fileSizeLimitBytes: 10 * 1024 * 1024)).CreateLogger();
		}
	}
}


/* ToDo:
 * 1. Right now, theme changing works in app, but the app does not react to the Windows system theme or transparency effects changing.*/

// Pages:
// Remove RegisterPage from OnLaunced - App.xaml.cs
// Remove VM and AddSingleton in IServiceProvider - App.xaml.cs
// Remove Page reg. AddTransient from IServiceProvider - App.xaml.cs
// Remove NavigationViewItem from Shell - ShellWindow.xaml
// Make sure the initital page is correct in OnLoaded - ShellWindow.xaml.cs