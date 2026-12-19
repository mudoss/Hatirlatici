using System.Collections.Generic;

namespace Alarmia.Core;

public sealed class AlarmStoreData
{
	public int Version { get; set; } = 1;

	public List<Alarm> Alarms { get; set; } = new List<Alarm>();
}
