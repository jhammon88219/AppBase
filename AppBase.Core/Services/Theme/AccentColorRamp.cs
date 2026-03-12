using System;
using System.Globalization;
using Windows.UI;

namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// Generates the full Windows accent color ramp (7 shades) from a single base color.
	/// Uses HSL lightness offsets reverse-engineered from Windows' accent palette algorithm.
	/// Light shades are used by WinUI in Dark theme, Dark shades in Light theme (for contrast).
	/// </summary>
	public static class AccentColorRamp
	{
		// Lightness step values matching Windows' accent palette generation.
		// Expressed as fractions of the 0.0–1.0 HSL lightness range.
		private const double Dark1Step = 28.5 / 255.0;
		private const double Dark2Step = 49.0 / 255.0;
		private const double Dark3Step = 74.5 / 255.0;
		private const double Light1Step = 39.0 / 255.0;
		private const double Light2Step = 70.0 / 255.0;
		private const double Light3Step = 103.0 / 255.0;

		/// <summary>
		/// Generates all seven accent color shades from a single base color.
		/// </summary>
		/// <param name="accent">The user-selected base accent color.</param>
		/// <returns>A ramp containing the base color and its six light/dark variants.</returns>
		public static AccentRamp Generate(Color accent)
		{
			(double h, double s, double l) = RgbToHsl(accent.R, accent.G, accent.B);

			return new AccentRamp
			{
				Base = accent,
				Dark1 = HslToColor(h, s, Math.Max(0, l - Dark1Step)),
				Dark2 = HslToColor(h, s, Math.Max(0, l - Dark2Step)),
				Dark3 = HslToColor(h, s, Math.Max(0, l - Dark3Step)),
				Light1 = HslToColor(h, s, Math.Min(1, l + Light1Step)),
				Light2 = HslToColor(h, s, Math.Min(1, l + Light2Step)),
				Light3 = HslToColor(h, s, Math.Min(1, l + Light3Step))
			};
		}

		/// <summary>
		/// Converts a hex string (#RRGGBB or RRGGBB) to a Color.
		/// Returns the Windows default blue (#0078D7) if parsing fails.
		/// </summary>
		public static Color ParseHex(string hex)
		{
			if (string.IsNullOrWhiteSpace(hex))
			{
				return DefaultAccentColor;
			}

			hex = hex.TrimStart('#');

			if (hex.Length != 6)
			{
				return DefaultAccentColor;
			}

			try
			{
				byte r = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
				byte g = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
				byte b = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
				return Color.FromArgb(255, r, g, b);
			}
			catch (FormatException)
			{
				return DefaultAccentColor;
			}
		}

		/// <summary>
		/// Converts a Color to a hex string in #RRGGBB format.
		/// </summary>
		public static string ToHex(Color color)
		{
			return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
		}

		/// <summary>
		/// The Windows default blue accent color, used as fallback.
		/// </summary>
		public static Color DefaultAccentColor => Color.FromArgb(255, 0, 120, 215);

		// HSL Conversion
		private static (double H, double S, double L) RgbToHsl(byte r, byte g, byte b)
		{
			double rNorm = r / 255.0;
			double gNorm = g / 255.0;
			double bNorm = b / 255.0;

			double max = Math.Max(rNorm, Math.Max(gNorm, bNorm));
			double min = Math.Min(rNorm, Math.Min(gNorm, bNorm));
			double l = (max + min) / 2.0;

			if (max == min)
			{
				return (0, 0, l);
			}

			double delta = max - min;
			double s = l > 0.5 ? delta / (2.0 - max - min) : delta / (max + min);
			double h;

			if (max == rNorm)
			{
				h = ((gNorm - bNorm) / delta + (gNorm < bNorm ? 6 : 0)) / 6.0;
			}
			else if (max == gNorm)
			{
				h = ((bNorm - rNorm) / delta + 2) / 6.0;
			}
			else
			{
				h = ((rNorm - gNorm) / delta + 4) / 6.0;
			}

			return (h, s, l);
		}
		private static Color HslToColor(double h, double s, double l)
		{
			double r;
			double g;
			double b;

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
				255,
				(byte)Math.Round(r * 255),
				(byte)Math.Round(g * 255),
				(byte)Math.Round(b * 255));
		}
		private static double HueToRgb(double p, double q, double t)
		{
			if (t < 0)
			{
				t += 1;
			}

			if (t > 1)
			{
				t -= 1;
			}

			if (t < 1.0 / 6.0)
			{
				return p + (q - p) * 6 * t;
			}

			if (t < 1.0 / 2.0)
			{
				return q;
			}

			if (t < 2.0 / 3.0)
			{
				return p + (q - p) * (2.0 / 3.0 - t) * 6;
			}

			return p;
		}
	}

	/// <summary>
	/// Contains the full set of accent color shades used by WinUI controls.
	/// </summary>
	public struct AccentRamp
	{
		/// <summary>The base accent color (SystemAccentColor).</summary>
		public Color Base { get; set; }
		/// <summary>Slightly darker shade. Used in Light theme for primary fills.</summary>
		public Color Dark1 { get; set; }
		/// <summary>Medium darker shade. Used in Light theme for hover states.</summary>
		public Color Dark2 { get; set; }
		/// <summary>Darkest shade. Used in Light theme for pressed states.</summary>
		public Color Dark3 { get; set; }
		/// <summary>Slightly lighter shade. Used in Dark theme for pressed states.</summary>
		public Color Light1 { get; set; }
		/// <summary>Medium lighter shade. Used in Dark theme for primary fills.</summary>
		public Color Light2 { get; set; }
		/// <summary>Lightest shade. Used in Dark theme for hover states.</summary>
		public Color Light3 { get; set; }
	}
}
