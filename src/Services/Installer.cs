using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows;
using Alarmia.Core;
using Microsoft.Win32;

namespace Alarmia.Services;

public static class Installer
{
	private const string UninstallKey = "Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\Hatirlatici";

	private static string InstallDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Hatirlatici");

	private static string InstalledExe => Path.Combine(InstallDir, "Hatirlatici.exe");

	private static string DesktopLink => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Hatırlatıcı.lnk");

	private static string StartMenuLink => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Hatırlatıcı.lnk");

	public static void Install()
	{
		Log.Init(AppPaths.DataDirectory);
		Loc.SetLanguage("auto");
		try
		{
			string processPath = Environment.ProcessPath;
			if (string.IsNullOrEmpty(processPath))
			{
				throw new InvalidOperationException("Unknown program path.");
			}
			StopOtherInstances();
			Directory.CreateDirectory(InstallDir);
			if (!string.Equals(Path.GetFullPath(processPath), Path.GetFullPath(InstalledExe), StringComparison.OrdinalIgnoreCase))
			{
				CopyWithRetry(processPath, InstalledExe);
			}
			TryShortcut(DesktopLink);
			TryShortcut(StartMenuLink);
			using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\Hatirlatici"))
			{
				if (registryKey != null)
				{
					registryKey.SetValue("DisplayName", "Hatırlatıcı");
					registryKey.SetValue("DisplayVersion", "1.0.0");
					registryKey.SetValue("Publisher", "Hatırlatıcı");
					registryKey.SetValue("DisplayIcon", InstalledExe);
					registryKey.SetValue("InstallLocation", InstallDir);
					registryKey.SetValue("UninstallString", "\"" + InstalledExe + "\" --uninstall");
					registryKey.SetValue("NoModify", 1, RegistryValueKind.DWord);
					registryKey.SetValue("NoRepair", 1, RegistryValueKind.DWord);
				}
			}
			MessageBox.Show(Loc.T("setup_done"), "Hatırlatıcı", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			Process.Start(new ProcessStartInfo(InstalledExe)
			{
				UseShellExecute = true,
				WorkingDirectory = InstallDir
			});
		}
		catch (Exception ex)
		{
			Log.Write("Install failed", ex);
			MessageBox.Show(Loc.F("setup_failed", ex.Message), "Hatırlatıcı", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	public static void Uninstall()
	{
		Log.Init(AppPaths.DataDirectory);
		Loc.SetLanguage("auto");
		try
		{
			bool flag = MessageBox.Show(Loc.T("uninstall_data"), "Hatırlatıcı", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			StopOtherInstances();
			try
			{
				StartupService.Set(enabled: false);
			}
			catch
			{
			}
			try
			{
				Registry.CurrentUser.DeleteSubKeyTree("Software\\Classes\\AppUserModelId\\Alarmia.Desktop", throwOnMissingSubKey: false);
			}
			catch
			{
			}
			try
			{
				Registry.CurrentUser.DeleteSubKeyTree("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\Hatirlatici", throwOnMissingSubKey: false);
			}
			catch
			{
			}
			try
			{
				File.Delete(DesktopLink);
			}
			catch
			{
			}
			try
			{
				File.Delete(StartMenuLink);
			}
			catch
			{
			}
			try
			{
				File.Delete(Path.Combine(Path.GetDirectoryName(StartMenuLink), "Alarmia.lnk"));
			}
			catch
			{
			}
			if (flag)
			{
				try
				{
					Directory.Delete(AppPaths.DataDirectory, recursive: true);
				}
				catch
				{
				}
			}
			string processPath = Environment.ProcessPath;
			if (!string.IsNullOrEmpty(processPath) && string.Equals(Path.GetDirectoryName(Path.GetFullPath(processPath)), Path.GetFullPath(InstallDir), StringComparison.OrdinalIgnoreCase))
			{
				Process.Start(new ProcessStartInfo("cmd.exe", "/c ping 127.0.0.1 -n 4 >nul & rmdir /s /q \"" + InstallDir + "\"")
				{
					CreateNoWindow = true,
					UseShellExecute = false,
					WindowStyle = ProcessWindowStyle.Hidden
				});
			}
			else
			{
				try
				{
					Directory.Delete(InstallDir, recursive: true);
				}
				catch
				{
				}
			}
			MessageBox.Show(Loc.T("uninstall_done"), "Hatırlatıcı", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			Log.Write("Uninstall failed", ex);
			MessageBox.Show(ex.Message, "Hatırlatıcı", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private static void TryShortcut(string path)
	{
		try
		{
			ShellShortcut.Create(path, InstalledExe, "Alarmia.Desktop", "Hatırlatıcı");
		}
		catch (Exception ex)
		{
			Log.Write("Shortcut failed: " + path, ex);
		}
	}

	private static void StopOtherInstances()
	{
		int id = Process.GetCurrentProcess().Id;
		List<Process> list = new List<Process>();
		list.AddRange(Process.GetProcessesByName("Hatirlatici"));
		list.AddRange(Process.GetProcessesByName("Alarmia"));
		foreach (Process item in list)
		{
			try
			{
				if (item.Id != id)
				{
					item.Kill();
					item.WaitForExit(5000);
				}
			}
			catch
			{
			}
			finally
			{
				item.Dispose();
			}
		}
	}

	private static void CopyWithRetry(string source, string target)
	{
		int num = 1;
		while (true)
		{
			try
			{
				File.Copy(source, target, overwrite: true);
				break;
			}
			catch (IOException) when (num < 10)
			{
				Thread.Sleep(500);
			}
			num++;
		}
	}
}
