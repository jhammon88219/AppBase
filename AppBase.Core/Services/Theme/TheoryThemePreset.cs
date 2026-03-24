using AppBase.Core.Helpers;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Represents a named preset background color for TheoryTheme.
	/// Provides a curated starting point for users before they use the custom color picker.
	/// </summary>
	public class TheoryThemePreset
	{
		/// <summary>
		/// Display name shown below the swatch.
		/// </summary>
		public string Name { get; }
		/// <summary>
		/// The background color hex string (e.g. "#1E2230").
		/// Passed directly to TheoryThemeService via settings.
		/// </summary>
		public string ColorHex { get; }
		/// <summary>
		/// Pre-computed brush for use in the swatch DataTemplate.
		/// Avoids needing a converter in XAML.
		/// </summary>
		public SolidColorBrush PresetBrush { get; }

		// CTOR
		public TheoryThemePreset(string name, string colorHex)
		{
			Name = name;
			ColorHex = colorHex;
			PresetBrush = new SolidColorBrush(ColorHelper.ParseHex(colorHex, Color.FromArgb(255, 128, 128, 128)));
		}
	}
}
