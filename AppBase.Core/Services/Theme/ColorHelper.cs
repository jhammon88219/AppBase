using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI;

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Provides color manipulation utilities for generating accent color shades.
	/// </summary>
	internal static class ColorHelper
	{
		/// <summary>
		/// Generates a lighter shade of the given color.
		/// </summary>
		/// <param name="color">The base color.</param>
		/// <param name="amount">How much lighter (0.0 to 1.0). Higher values = lighter.</param>
		/// <returns>A lighter shade of the color.</returns>
		public static Color Lighten(Color color, double amount)
		{
			(double h, double s, double l) = RgbToHsl(color);
			l = Math.Min(1.0, l + amount);
			return HslToRgb(h, s, l, color.A);
		}

		/// <summary>
		/// Generates a darker shade of the given color.
		/// </summary>
		/// <param name="color">The base color.</param>
		/// <param name="amount">How much darker (0.0 to 1.0). Higher values = darker.</param>
		/// <returns>A darker shade of the color.</returns>
		public static Color Darken(Color color, double amount)
		{
			(double h, double s, double l) = RgbToHsl(color);
			l = Math.Max(0.0, l - amount);
			return HslToRgb(h, s, l, color.A);
		}

		/// <summary>
		/// Generates the full accent color palette from a base color.
		/// </summary>
		/// <param name="baseColor">The base accent color.</param>
		/// <returns>A tuple containing Light3, Light2, Light1, Base, Dark1, Dark2, Dark3.</returns>
		public static AccentColorShades GenerateAccentShades(Color baseColor)
		{
			return new AccentColorShades
			{
				Light3 = Lighten(baseColor, 0.30),
				Light2 = Lighten(baseColor, 0.20),
				Light1 = Lighten(baseColor, 0.10),
				Base = baseColor,
				Dark1 = Darken(baseColor, 0.10),
				Dark2 = Darken(baseColor, 0.20),
				Dark3 = Darken(baseColor, 0.30)
			};
		}

		/// <summary>
		/// Converts an RGB color to HSL (Hue, Saturation, Lightness).
		/// </summary>
		private static (double H, double S, double L) RgbToHsl(Color color)
		{
			double r = color.R / 255.0;
			double g = color.G / 255.0;
			double b = color.B / 255.0;

			double max = Math.Max(r, Math.Max(g, b));
			double min = Math.Min(r, Math.Min(g, b));
			double delta = max - min;

			double h = 0;
			double s = 0;
			double l = (max + min) / 2.0;

			if (delta != 0)
			{
				s = l < 0.5 ? delta / (max + min) : delta / (2.0 - max - min);

				if (max == r)
				{
					h = ((g - b) / delta) + (g < b ? 6 : 0);
				}
				else if (max == g)
				{
					h = ((b - r) / delta) + 2;
				}
				else
				{
					h = ((r - g) / delta) + 4;
				}

				h /= 6.0;
			}

			return (h, s, l);
		}

		/// <summary>
		/// Converts HSL values back to an RGB color.
		/// </summary>
		private static Color HslToRgb(double h, double s, double l, byte alpha)
		{
			double r, g, b;

			if (s == 0)
			{
				r = g = b = l;
			}
			else
			{
				double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
				double p = 2 * l - q;

				r = HueToRgb(p, q, h + 1.0 / 3.0);
				g = HueToRgb(p, q, h);
				b = HueToRgb(p, q, h - 1.0 / 3.0);
			}

			return Color.FromArgb(
				alpha,
				(byte)Math.Round(r * 255),
				(byte)Math.Round(g * 255),
				(byte)Math.Round(b * 255));
		}

		/// <summary>
		/// Helper for HSL to RGB conversion.
		/// </summary>
		private static double HueToRgb(double p, double q, double t)
		{
			if (t < 0) t += 1;
			if (t > 1) t -= 1;

			if (t < 1.0 / 6.0) return p + (q - p) * 6 * t;
			if (t < 1.0 / 2.0) return q;
			if (t < 2.0 / 3.0) return p + (q - p) * (2.0 / 3.0 - t) * 6;

			return p;
		}
	}

	/// <summary>
	/// Contains the seven accent color shades.
	/// </summary>
	internal struct AccentColorShades
	{
		public Color Light3 { get; set; }
		public Color Light2 { get; set; }
		public Color Light1 { get; set; }
		public Color Base { get; set; }
		public Color Dark1 { get; set; }
		public Color Dark2 { get; set; }
		public Color Dark3 { get; set; }
	}
}
