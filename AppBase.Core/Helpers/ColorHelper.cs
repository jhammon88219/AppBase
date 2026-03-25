using AppBase.Core.Services.Theme;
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
				return Color.FromArgb(255,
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
		/// Uses ThemeTokens.Luminance.PolarityThreshold as the decision boundary.
		/// Use to ensure readable text on colored backgrounds.
		/// </summary>
		public static Color GetTextOnColor(Color background)
		{
			double luminance = GetLuminance(background.R, background.G, background.B);

			return luminance > SharedThemeTokens.Luminance.PolarityThreshold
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
		/// <summary>
		/// Converts an RGB color to HSL (hue 0–360, saturation 0–1, lightness 0–1).
		/// </summary>
		public static (double h, double s, double l) RgbToHsl(byte r, byte g, byte b)
		{
			double rd = r / 255.0;
			double gd = g / 255.0;
			double bd = b / 255.0;

			double max = Math.Max(rd, Math.Max(gd, bd));
			double min = Math.Min(rd, Math.Min(gd, bd));
			double delta = max - min;

			double l = (max + min) / 2.0;
			double h = 0.0;
			double s = 0.0;

			if (delta > 0.0)
			{
				s = l > 0.5
					? delta / (2.0 - max - min)
					: delta / (max + min);

				if (max == rd)
				{
					h = ((gd - bd) / delta + (gd < bd ? 6.0 : 0.0)) / 6.0;
				}
				else if (max == gd)
				{
					h = ((bd - rd) / delta + 2.0) / 6.0;
				}
				else
				{
					h = ((rd - gd) / delta + 4.0) / 6.0;
				}
			}

			return (h * 360.0, s, l);
		}
		/// <summary>
		/// Converts HSL values (hue 0–360, saturation 0–1, lightness 0–1) to a Color.
		/// </summary>
		public static Color HslToColor(double h, double s, double l)
		{
			h /= 360.0;

			double r, g, b;

			if (s == 0.0)
			{
				r = g = b = l;
			}
			else
			{
				double q = l < 0.5 ? l * (1.0 + s) : l + s - (l * s);
				double p = (2.0 * l) - q;

				r = HueToRgb(p, q, h + (1.0 / 3.0));
				g = HueToRgb(p, q, h);
				b = HueToRgb(p, q, h - (1.0 / 3.0));
			}

			return Color.FromArgb(
				255,
				(byte)Math.Round(r * 255.0),
				(byte)Math.Round(g * 255.0),
				(byte)Math.Round(b * 255.0));
		}
		/// <summary>
		/// Helper for HslToColor — maps a hue component to an RGB channel value.
		/// </summary>
		private static double HueToRgb(double p, double q, double t)
		{
			if (t < 0.0) t += 1.0;
			if (t > 1.0) t -= 1.0;
			if (t < 1.0 / 6.0) return p + ((q - p) * 6.0 * t);
			if (t < 1.0 / 2.0) return q;
			if (t < 2.0 / 3.0) return p + ((q - p) * ((2.0 / 3.0) - t) * 6.0);
			return p;
		}
	}
}
