using System;
using Microsoft.Win32;

namespace Alarmia.Services;

public static class StartupService
{
	private const string RunKeyPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";

	private const string ValueName = "Alarmia";

	private static string Command => "\"" + Environment.ProcessPath + "\" --background";

	public static bool IsEnabled()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run");
			return registryKey?.GetValue("Alarmia") is string;
		}
		catch
		{
			return false;
		}
	}

	public static void Set(bool enabled)
	{
		using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run");
		if (registryKey == null)
		{
			throw new InvalidOperationException("Cannot open the Windows Run registry key.");
		}
		if (enabled)
		{
			registryKey.SetValue("Alarmia", Command, RegistryValueKind.String);
		}
		else
		{
			registryKey.DeleteValue("Alarmia", throwOnMissingValue: false);
		}
	}

	public static void RefreshIfEnabled()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true);
			if (registryKey?.GetValue("Alarmia") is string a && !string.Equals(a, Command, StringComparison.OrdinalIgnoreCase))
			{
				registryKey.SetValue("Alarmia", Command, RegistryValueKind.String);
			}
		}
		catch
		{
		}
	}
}
