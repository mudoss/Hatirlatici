using System;

namespace Alarmia.Core;

public sealed class FiredAlarm
{
	public Alarm Alarm { get; }

	public DateTime ScheduledFor { get; }

	public bool Missed { get; }

	public FiredAlarm(Alarm alarm, DateTime scheduledFor, bool missed)
	{
		Alarm = alarm;
		ScheduledFor = scheduledFor;
		Missed = missed;
	}
}
