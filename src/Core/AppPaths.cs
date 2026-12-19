using System;
using System.IO;

namespace Alarmia.Core;

public static class AppPaths
{
	public static string DataDirectory => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Alarmia");

	public static string EnsureDataDirectory()
	{
		string dataDirectory = DataDirectory;
		try
		{
			Directory.CreateDirectory(dataDirectory);
			HideDirectory(dataDirectory);
		}
		catch
		{
		}
		return dataDirectory;
	}

	public static void HideDirectory(string path)
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			if (directoryInfo.Exists && (directoryInfo.Attributes & FileAttributes.Hidden) == 0)
			{
				directoryInfo.Attributes |= FileAttributes.Hidden;
			}
		}
		catch
		{
		}
	}

	public static void HideIfDataDirectory(string path)
	{
		try
		{
			string a = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar);
			string b = Path.GetFullPath(DataDirectory).TrimEnd(Path.DirectorySeparatorChar);
			if (string.Equals(a, b, StringComparison.OrdinalIgnoreCase))
			{
				HideDirectory(path);
			}
		}
		catch
		{
		}
	}
}
