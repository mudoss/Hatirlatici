using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Alarmia.Core;

public sealed class AlarmStore
{
	private readonly string _path;

	private readonly object _gate = new object();

	public bool LoadFailed { get; private set; }

	public AlarmStore(string directory)
	{
		_path = Path.Combine(directory, "alarms.json");
	}

	public List<Alarm> Load()
	{
		lock (_gate)
		{
			bool hadError;
			AlarmStoreData alarmStoreData = SafeJson.Read<AlarmStoreData>(_path, out hadError);
			LoadFailed = hadError;
			List<Alarm> list = new List<Alarm>();
			HashSet<Guid> hashSet = new HashSet<Guid>();
			if (alarmStoreData?.Alarms != null)
			{
				foreach (Alarm alarm in alarmStoreData.Alarms)
				{
					if (alarm != null)
					{
						alarm.Sanitize();
						if (alarm.Id == Guid.Empty || !hashSet.Add(alarm.Id))
						{
							alarm.Id = Guid.NewGuid();
							hashSet.Add(alarm.Id);
						}
						list.Add(alarm);
					}
				}
			}
			return list;
		}
	}

	public void Save(IEnumerable<Alarm> alarms)
	{
		lock (_gate)
		{
			SafeJson.Write(_path, new AlarmStoreData
			{
				Alarms = alarms.ToList()
			});
		}
	}
}
