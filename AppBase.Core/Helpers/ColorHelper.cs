using System;
using Windows.UI;

namespace AppBase.Core.Helpers
{
	/// <summary>
	/// Shared color utility methods used across theme services and ViewModels.
	/// Centralizes hex parsing, color conversion, alpha manipulation, and
	/// WCAG luminance-based text color selection.
	/// </summary>
	public static class ColorHelper
	{
		/// <summary>
		/// Parses a "#RRGGBB" hex string into a fully opaque Color.
		/// Returns the specified fallback color if the string is malformed.
		/// </summary>
		public static Color ParseHex(string hex, Color fallback)
		{
			hex = hex.TrimStart('#');

			if (hex.Length != 6)
			{
				return fallback;
			}

			try
			{
				return Color.FromArgb(
					255,
					Convert.ToByte(hex.Substring(0, 2), 16),
					Convert.ToByte(hex.Substring(2, 2), 16),
					Convert.ToByte(hex.Substring(4, 2), 16));
			}
			catch (FormatException)
			{
				return fallback;
			}
		}

		/// <summary>
		/// Converts a Color to a "#RRGGBB" hex string.
		/// </summary>
		public static string ToHex(Color color)
		{
			return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
		}

		/// <summary>
		/// Returns a copy of the color with the specified alpha byte.
		/// </summary>
		public static Color WithAlpha(Color color, byte alpha)
		{
			return Color.FromArgb(alpha, color.R, color.G, color.B);
		}

		/// <summary>
		/// Returns white or near-black based on WCAG relative luminance of the given color.
		/// Use to ensure readable text on colored backgrounds.
		/// </summary>
		public static Color GetTextOnColor(Color background)
		{
			double luminance = GetLuminance(background.R, background.G, background.B);

			return luminance > 0.40
				? Color.FromArgb(255, 20, 20, 20)
				: Color.FromArgb(255, 240, 239, 235);
		}

		/// <summary>
		/// Computes WCAG relative luminance for a given RGB color.
		/// </summary>
		public static double GetLuminance(byte r, byte g, byte b)
		{
			double rd = r / 255.0;
			double gd = g / 255.0;
			double bd = b / 255.0;

			rd = rd <= 0.03928 ? rd / 12.92 : Math.Pow((rd + 0.055) / 1.055, 2.4);
			gd = gd <= 0.03928 ? gd / 12.92 : Math.Pow((gd + 0.055) / 1.055, 2.4);
			bd = bd <= 0.03928 ? bd / 12.92 : Math.Pow((bd + 0.055) / 1.055, 2.4);

			return (0.2126 * rd) + (0.7152 * gd) + (0.0722 * bd);
		}
	}
}
