using System.Collections.Generic;

namespace Alarmia.Core;

public sealed class ProcessResult
{
	public List<FiredAlarm> Fired { get; } = new List<FiredAlarm>();

	public bool Changed { get; set; }
}
