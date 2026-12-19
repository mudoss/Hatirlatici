using System;
using System.IO;

namespace Alarmia.Core;

public static class Log
{
	private static readonly object Gate = new object();

	private static string? _path;

	public static void Init(string directory)
	{
		try
		{
			Directory.CreateDirectory(directory);
			AppPaths.HideIfDataDirectory(directory);
			_path = Path.Combine(directory, "alarmia.log");
			FileInfo fileInfo = new FileInfo(_path);
			if (fileInfo.Exists && fileInfo.Length > 524288)
			{
				File.Delete(_path);
			}
		}
		catch
		{
			_path = null;
		}
	}

	public static void Write(string message)
	{
		string path = _path;
		if (path == null)
		{
			return;
		}
		try
		{
			lock (Gate)
			{
				File.AppendAllText(path, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + message + Environment.NewLine);
			}
		}
		catch
		{
		}
	}

	public static void Write(string message, Exception ex)
	{
		Write(message + ": " + ex);
	}
}
