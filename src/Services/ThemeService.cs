using System;
using System.Windows;
using System.Windows.Media;
using Alarmia.Core;

namespace Alarmia.Services;

public static class ThemeService
{
	public static bool IsWindows11 => Environment.OSVersion.Version.Build >= 22000;

	public static bool ResolveWin11(AppSettings s)
	{
		if (!(s.WindowStyle == "win11"))
		{
			if (s.WindowStyle == "auto")
			{
				return IsWindows11;
			}
			return false;
		}
		return true;
	}

	public static bool ResolveDark(AppSettings s)
	{
		if (!(s.Theme == "dark"))
		{
			if (s.Theme == "system")
			{
				return SystemAccent.SystemUsesDarkMode();
			}
			return false;
		}
		return true;
	}

	public static void Apply(AppSettings s)
	{
		bool flag = ResolveDark(s);
		bool flag2 = ResolveWin11(s);
		Color color = AdjustAccent(SystemAccent.GetAccent(), flag);
		Color color2 = ((Luma(color) > 0.6) ? Color.FromRgb(16, 16, 18) : Colors.White);
		if (flag)
		{
			SetBrush("BgBrush", Color.FromRgb(18, 18, 21));
			SetBrush("SurfaceBrush", Color.FromRgb(29, 29, 34));
			SetBrush("Surface2Brush", Color.FromRgb(42, 42, 49));
			SetBrush("TextBrush", Color.FromRgb(243, 243, 247));
			SetBrush("SubTextBrush", Color.FromRgb(155, 155, 166));
			SetBrush("LineBrush", Color.FromRgb(46, 46, 53));
			SetBrush("TrackOffBrush", Color.FromRgb(60, 60, 69));
			SetBrush("KnobOffBrush", Color.FromRgb(169, 169, 179));
			SetBrush("OverlayBrush", Color.FromArgb(179, 0, 0, 0));
		}
		else
		{
			SetBrush("BgBrush", Color.FromRgb(242, 242, 246));
			SetBrush("SurfaceBrush", Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue));
			SetBrush("Surface2Brush", Color.FromRgb(234, 234, 240));
			SetBrush("TextBrush", Color.FromRgb(18, 18, 22));
			SetBrush("SubTextBrush", Color.FromRgb(107, 107, 118));
			SetBrush("LineBrush", Color.FromRgb(221, 221, 228));
			SetBrush("TrackOffBrush", Color.FromRgb(201, 201, 210));
			SetBrush("KnobOffBrush", Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue));
			SetBrush("OverlayBrush", Color.FromArgb(128, 0, 0, 0));
		}
		SetBrush("AccentBrush", color);
		SetBrush("AccentTrackBrush", Color.FromArgb(136, color.R, color.G, color.B));
		SetBrush("AccentSoftBrush", Color.FromArgb(38, color.R, color.G, color.B));
		SetBrush("OnAccentBrush", color2);
		SetBrush("DangerBrush", Color.FromRgb(232, 17, 35));
		Application.Current.Resources["Win11Visibility"] = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
		Application.Current.Resources["Win10Visibility"] = (flag2 ? Visibility.Collapsed : Visibility.Visible);
		SetRadius("RadiusWindow", flag2 ? 14 : 0);
		SetRadius("RadiusCard", flag2 ? 16 : 0);
		SetRadius("RadiusButton", flag2 ? 12 : 0);
		SetRadius("RadiusSmall", flag2 ? 8 : 0);
	}

	private static void SetBrush(string key, Color color)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color);
		solidColorBrush.Freeze();
		Application.Current.Resources[key] = solidColorBrush;
	}

	private static void SetRadius(string key, double value)
	{
		Application.Current.Resources[key] = new CornerRadius(value);
	}

	private static double Luma(Color c)
	{
		return (0.299 * (double)(int)c.R + 0.587 * (double)(int)c.G + 0.114 * (double)(int)c.B) / 255.0;
	}

	private static Color AdjustAccent(Color c, bool dark)
	{
		double num = Luma(c);
		if (dark && num < 0.32)
		{
			return Blend(c, Colors.White, 0.3);
		}
		if (!dark && num > 0.72)
		{
			return Blend(c, Colors.Black, 0.25);
		}
		return c;
	}

	private static Color Blend(Color a, Color b, double t)
	{
		return Color.FromRgb((byte)((double)(int)a.R + (double)(b.R - a.R) * t), (byte)((double)(int)a.G + (double)(b.G - a.G) * t), (byte)((double)(int)a.B + (double)(b.B - a.B) * t));
	}
}
