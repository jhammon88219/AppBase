using AppBase.Constants;
using AppBase.Core.Constants;
using MicroScada.Core.Services.Connection;
using MicroScada.Core.Services.Tags;
using MicroScada.Core.ViewModels;
using AppBase.Core.Services.Theme;
using AppBase.Core.Services.Theme.Native;
using AppBase.Core.Services.Theme.Theory;
using AppBase.Core.ViewModels;
using AppBase.Pages;
using AppBase.Pages.SettingsPages;
using AppBase.Services.Dialog;
using AppBase.Services.Navigation;
using AppBase.Services.Settings;
using AppBase.Core.Services.Toast;
using AppBase.Core.Services.Windowing;
using AppBase.Services.Windowing;
using AppBase.Shell;
using AppBase.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Serilog;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AppBase
{
	public partial class App : Application
	{
		// Private Fields
		private Window? _shellWindow;
		private ILogger<App> _logger = null!;

		// Public Fields
		public IServiceProvider Services { get; }

		// CTOR ---
		public App()
		{
			InitializeComponent();

			ConfigureLogging();
			Services = ConfigureServices();
			_logger = Services.GetRequiredService<ILogger<App>>();

			this.UnhandledException += OnUnhandledException;
			AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;
			TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

			Log.Information("Application started");
		}

		// Private Helpers
		private static void ConfigureLogging()
		{
			string logDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppIdentity.AppName, "Logs");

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
			services.AddSingleton<INativeBackdropService, NativeBackdropService>();
			services.AddSingleton<INativeAccentColorService, NativeAccentColorService>();
			services.AddSingleton<ITheoryThemeService, TheoryThemeService>();
			services.AddSingleton<IToastNotificationService, ToastNotificationService>();
			services.AddSingleton<IWindowManagerService, WindowManagerService>();

			// MicroScada Services
			services.AddSingleton<IConnectionService, ConnectionService>();
			services.AddSingleton<ITagService, TagService>();

			// ViewModels
			services.AddSingleton<HomeViewModel>();
			services.AddSingleton<SettingsViewModel>();
			services.AddSingleton<ShellViewModel>();
			services.AddSingleton<ControlDemoViewModel>();
			services.AddSingleton<ThemeSettingsViewModel>();

			// MicroScada ViewModels
			services.AddSingleton<DeviceManagerViewModel>();
			services.AddSingleton<MonitorViewModel>();

			// Window
			services.AddSingleton<ShellWindow>();

			// Pages
			services.AddTransient<HomePage>();
			services.AddTransient<SettingsPage>();
			services.AddTransient<ControlDemoPage>();
			services.AddTransient<ThemeSettingsPage>();

			// MicroScada Pages
			services.AddTransient<DeviceManagerPage>();
			services.AddTransient<MonitorPage>();

			return services.BuildServiceProvider();
		}

		// Event Handlers
		protected override void OnLaunched(LaunchActivatedEventArgs args)
		{
			INavigationService navigationService = Services.GetRequiredService<INavigationService>();
			// Register Pages Here
			navigationService.RegisterPage(PageKeys.Home, typeof(HomePage));
			navigationService.RegisterPage(PageKeys.Settings, typeof(SettingsPage));
			navigationService.RegisterPage(PageKeys.ControlDemo, typeof(ControlDemoPage));
			navigationService.RegisterPage(PageKeys.DeviceManager, typeof(DeviceManagerPage));
			navigationService.RegisterPage(PageKeys.Monitor, typeof(MonitorPage));

			#region Move to Helpers???
			// Pre-inject TheoryTheme resources before the window opens so controls
			// see the correct palette on their very first render — mirrors the
			// NativeAccentColorService pre-injection pattern.
			ISettingsService settingsService = Services.GetRequiredService<ISettingsService>();
			if (settingsService.Settings.ThemeMode == ThemeMode.TheoryTheme)
			{
				ITheoryThemeService theoryThemeService = Services.GetRequiredService<ITheoryThemeService>();
				theoryThemeService.Apply();
			}

			// Pre-inject accent color override (auto-skips if TheoryTheme is active).
			INativeAccentColorService accentColorService = Services.GetRequiredService<INativeAccentColorService>();
			accentColorService.ApplyAccentColor();
			#endregion

			_shellWindow = Services.GetRequiredService<ShellWindow>();
			_shellWindow.Activate();
		}
		private void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
		{
			_logger.LogCritical(e.Exception, "Unhandled exception: {Message}", e.Message);
			System.Diagnostics.Debug.WriteLine($"[CRASH] {e.Exception}");
			e.Handled = true;
		}
		private void OnDomainUnhandledException(object sender, System.UnhandledExceptionEventArgs e)
		{
			Exception? ex = e.ExceptionObject as Exception;
			_logger.LogCritical(ex, "AppDomain unhandled exception. IsTerminating: {IsTerminating}", e.IsTerminating);
			System.Diagnostics.Debug.WriteLine($"[DOMAIN CRASH] {e.ExceptionObject}");
		}
		private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
		{
			_logger.LogCritical(e.Exception, "Unobserved task exception.");
			System.Diagnostics.Debug.WriteLine($"[TASK CRASH] {e.Exception}");
			e.SetObserved();
		}
	}
}