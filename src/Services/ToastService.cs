using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Alarmia.Core;
using Microsoft.Win32;
using Windows.Data.Xml.Dom;
using Windows.UI.Notifications;

namespace Alarmia.Services;

public static class ToastService
{
	public const string AppId = "Alarmia.Desktop";

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	private static extern void SetCurrentProcessExplicitAppUserModelID([MarshalAs(UnmanagedType.LPWStr)] string appId);

	public static void Initialize(string iconPngPath)
	{
		try
		{
			SetCurrentProcessExplicitAppUserModelID("Alarmia.Desktop");
		}
		catch (Exception ex)
		{
			Log.Write("SetCurrentProcessExplicitAppUserModelID failed", ex);
		}
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Classes\\AppUserModelId\\Alarmia.Desktop");
			registryKey?.SetValue("DisplayName", "Hatırlatıcı");
			registryKey?.SetValue("IconUri", iconPngPath);
			registryKey?.SetValue("ShowInSettings", 1, RegistryValueKind.DWord);
		}
		catch (Exception ex2)
		{
			Log.Write("AppUserModelId registry registration failed", ex2);
		}
		try
		{
			string processPath = Environment.ProcessPath;
			if (!string.IsNullOrEmpty(processPath))
			{
				string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
				string shortcutPath = Path.Combine(folderPath, "Hatırlatıcı.lnk");
				try
				{
					File.Delete(Path.Combine(folderPath, "Alarmia.lnk"));
				}
				catch
				{
				}
				ShellShortcut.Create(shortcutPath, processPath, "Alarmia.Desktop", "Hatırlatıcı");
			}
		}
		catch (Exception ex3)
		{
			Log.Write("Start Menu shortcut creation failed", ex3);
		}
	}

	public static string? ShowAlarm(string title, string body, Guid alarmId)
	{
		return Show(BuildXml(title, body), alarmId.ToString("N"));
	}

	public static string? ShowTest()
	{
		return Show(BuildXml(Loc.T("toast_test_title"), Loc.T("toast_test_body")), "test");
	}

	public static string? ShowInfo(string title, string body)
	{
		return Show(BuildXml(title, body), "info");
	}

	private static string BuildXml(string title, string body)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<toast>");
		stringBuilder.Append("<visual><binding template=\"ToastGeneric\"><text>").Append(Esc(title)).Append("</text><text>")
			.Append(Esc(body))
			.Append("</text></binding></visual>");
		stringBuilder.Append("<audio src=\"ms-winsoundevent:Notification.Default\"/>");
		stringBuilder.Append("</toast>");
		return stringBuilder.ToString();
	}

	private static string Esc(string value)
	{
		return SecurityElement.Escape(value) ?? "";
	}

	private static string? Show(string xml, string tag)
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			ToastNotification notification = new ToastNotification(xmlDocument)
			{
				Tag = tag,
				Group = "alarmia"
			};
			ToastNotifier toastNotifier = ToastNotificationManager.CreateToastNotifier("Alarmia.Desktop");
			toastNotifier.Show(notification);
			try
			{
				NotificationSetting setting = toastNotifier.Setting;
				if (setting != NotificationSetting.Enabled)
				{
					return Loc.F("toast_disabled", setting.ToString());
				}
			}
			catch (Exception ex)
			{
				Log.Write("Could not read notification setting (ignored)", ex);
			}
			return null;
		}
		catch (Exception ex2)
		{
			Log.Write("Toast failed", ex2);
			return Loc.F("toast_failed", ex2.Message);
		}
	}
}
