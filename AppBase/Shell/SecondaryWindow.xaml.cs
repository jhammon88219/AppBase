using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AppBase.Shell
{
	public sealed partial class SecondaryWindow : Window
	{
		public Frame RootFrame => this.RootFrameElement;
		public Grid RootPanel => this.RootGrid;

		public SecondaryWindow()
		{
			this.InitializeComponent();
			this.ExtendsContentIntoTitleBar = true;
			this.SetTitleBar(AppTitleBar);
		}

		public void SetTitle(string title)
		{
			AppTitleTextBlock.Text = title;
			this.Title = title;
		}

		/// <summary>
		/// Forces all {ThemeResource} bindings on this window's visual tree to
		/// re-evaluate by briefly toggling RequestedTheme then restoring it.
		/// Mirrors NativeThemeService.ForceThemeRefresh() for the main window.
		/// </summary>
		public void ForceThemeRefresh(ElementTheme desiredTheme)
		{
			ElementTheme toggleTarget = desiredTheme switch
			{
				ElementTheme.Light => ElementTheme.Dark,
				ElementTheme.Dark => ElementTheme.Light,
				_ => RootGrid.ActualTheme == ElementTheme.Dark
					? ElementTheme.Light
					: ElementTheme.Dark
			};

			RootGrid.RequestedTheme = toggleTarget;
			RootGrid.RequestedTheme = desiredTheme;
		}
	}
}
