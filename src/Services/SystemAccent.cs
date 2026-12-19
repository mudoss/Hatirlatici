using System;
using System.Windows.Media;
using Microsoft.Win32;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace Alarmia.Services;

public static class SystemAccent
{
	private static UISettings? _ui;

	public static event Action? Changed;

	public static void StartWatching()
	{
		try
		{
			_ui = new UISettings();
			_ui.ColorValuesChanged += delegate
			{
				SystemAccent.Changed?.Invoke();
			};
		}
		catch
		{
			_ui = null;
		}
	}

	public static System.Windows.Media.Color GetAccent()
	{
		try
		{
			Windows.UI.Color colorValue = (_ui ?? new UISettings()).GetColorValue(UIColorType.Accent);
			return System.Windows.Media.Color.FromRgb(colorValue.R, colorValue.G, colorValue.B);
		}
		catch
		{
		}
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\DWM");
			if (registryKey?.GetValue("AccentColor") is int num)
			{
				byte r = (byte)(num & 0xFF);
				byte g = (byte)((num >> 8) & 0xFF);
				byte b = (byte)((num >> 16) & 0xFF);
				return System.Windows.Media.Color.FromRgb(r, g, b);
			}
		}
		catch
		{
		}
		return System.Windows.Media.Color.FromRgb(0, 120, 212);
	}

	public static bool SystemUsesDarkMode()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize");
			if (registryKey?.GetValue("AppsUseLightTheme") is int num)
			{
				return num == 0;
			}
		}
		catch
		{
		}
		return true;
	}
}
