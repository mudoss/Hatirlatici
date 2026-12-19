using System;
using System.IO;

namespace Alarmia.Core;

public sealed class SettingsStore
{
	private readonly string _path;

	public SettingsStore(string directory)
	{
		_path = Path.Combine(directory, "settings.json");
	}

	public AppSettings Load()
	{
		bool hadError;
		AppSettings? obj = SafeJson.Read<AppSettings>(_path, out hadError) ?? new AppSettings();
		obj.Sanitize();
		return obj;
	}

	public void Save(AppSettings settings)
	{
		try
		{
			SafeJson.Write(_path, settings);
		}
		catch (Exception ex)
		{
			Log.Write("Could not save settings", ex);
		}
	}
}
