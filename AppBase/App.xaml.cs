using AppBase.Pages;
using AppBase.Services.Navigation;
using AppBase.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using System;

namespace AppBase
{
    public partial class App : Application
    {
        private Window? _window;
		public IServiceProvider Services { get; }

		/* Ctor */
		public App()
        {
            InitializeComponent();
			Services = ConfigureServices();
		}

		/* Service Provider */
		private static IServiceProvider ConfigureServices()
		{
			var services = new ServiceCollection();
			services.AddLogging();

			// Services
			services.AddSingleton<INavigationService, NavigationService>();

			// ViewModels
			services.AddTransient<NavigationShellViewModel>();
			services.AddTransient<HomeViewModel>();
			services.AddTransient<SettingsViewModel>();
			services.AddTransient<AboutViewModel>();

			// Pages
			services.AddTransient<NavigationShellPage>();
			services.AddTransient<HomePage>();
			services.AddTransient<SettingsPage>();
			services.AddTransient<AboutPage>();

			return services.BuildServiceProvider();
		}
		/* App */
		protected override void OnLaunched(LaunchActivatedEventArgs args)
		{
			_window = new MainWindow();
			_window.Content = Services.GetRequiredService<NavigationShellPage>();
			_window.Activate();
		}
	}
}
