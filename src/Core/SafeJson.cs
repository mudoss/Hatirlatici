using System;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Alarmia.Core;

internal static class SafeJson
{
	private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
	{
		WriteIndented = true,
		PropertyNameCaseInsensitive = true
	};

	public static T? Read<T>(string path, out bool hadError) where T : class
	{
		hadError = false;
		string[] array = new string[2]
		{
			path,
			path + ".bak"
		};
		foreach (string text in array)
		{
			if (!File.Exists(text))
			{
				continue;
			}
			try
			{
				T val = JsonSerializer.Deserialize<T>(File.ReadAllText(text, Encoding.UTF8), Options);
				if (val != null)
				{
					return val;
				}
				hadError = true;
			}
			catch (Exception ex) when (ex is JsonException || ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException)
			{
				hadError = true;
				Log.Write("Could not read " + text, ex);
				if (text == path)
				{
					Quarantine(path);
				}
			}
		}
		return null;
	}

	public static void Write<T>(string path, T value)
	{
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
			AppPaths.HideIfDataDirectory(directoryName);
		}
		string contents = JsonSerializer.Serialize(value, Options);
		string text = path + ".tmp";
		File.WriteAllText(text, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		if (File.Exists(path))
		{
			File.Replace(text, path, path + ".bak", ignoreMetadataErrors: true);
		}
		else
		{
			File.Move(text, path);
		}
	}

	private static void Quarantine(string path)
	{
		try
		{
			string destFileName = path + ".corrupt-" + DateTime.Now.ToString("yyyyMMddHHmmss");
			File.Move(path, destFileName);
		}
		catch (Exception ex)
		{
			Log.Write("Could not quarantine " + path, ex);
		}
	}
}
