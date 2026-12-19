using System;
using System.Collections.Generic;

namespace Alarmia.Core;

public static class AlarmScheduler
{
	public static readonly TimeSpan MissedThreshold = TimeSpan.FromSeconds(90.0);

	public static int ActiveMask(Alarm alarm)
	{
		if (alarm.Days != 0)
		{
			if (!alarm.Recurring)
			{
				return alarm.Remaining;
			}
			return alarm.Days;
		}
		return 0;
	}

	public static DateTime NextOccurrence(int hour, int minute, DateTime after, int days = 0)
	{
		DateTime date = after.Date;
		for (int i = 0; i <= 8; i++)
		{
			DateTime dateTime = new DateTime(date.Year, date.Month, date.Day, hour, minute, 0, DateTimeKind.Unspecified).AddDays(i);
			if (dateTime > after && (days == 0 || (days & Alarm.Bit(dateTime.DayOfWeek)) != 0))
			{
				return dateTime;
			}
		}
		return new DateTime(date.Year, date.Month, date.Day, hour, minute, 0, DateTimeKind.Unspecified).AddDays(1.0);
	}

	public static DateTime? PreviousOccurrence(int hour, int minute, DateTime atOrBefore, int days)
	{
		DateTime date = atOrBefore.Date;
		for (int i = 0; i <= 8; i++)
		{
			DateTime dateTime = new DateTime(date.Year, date.Month, date.Day, hour, minute, 0, DateTimeKind.Unspecified).AddDays(-i);
			if (dateTime <= atOrBefore && (days == 0 || (days & Alarm.Bit(dateTime.DayOfWeek)) != 0))
			{
				return dateTime;
			}
		}
		return null;
	}

	public static DateTime DueFor(Alarm alarm)
	{
		DateTime value = alarm.Date.Value;
		return new DateTime(value.Year, value.Month, value.Day, alarm.Hour, alarm.Minute, 0, DateTimeKind.Unspecified);
	}

	public static void Arm(Alarm alarm, DateTime now)
	{
		if (!alarm.Enabled)
		{
			alarm.NextDue = null;
		}
		else if (alarm.Date.HasValue)
		{
			DateTime dateTime = DueFor(alarm);
			if (dateTime <= now)
			{
				alarm.Enabled = false;
				alarm.NextDue = null;
			}
			else
			{
				alarm.NextDue = dateTime;
			}
		}
		else
		{
			if (alarm.Days != 0 && !alarm.Recurring)
			{
				alarm.Remaining = alarm.Days;
			}
			alarm.NextDue = NextOccurrence(alarm.Hour, alarm.Minute, now, ActiveMask(alarm));
		}
	}

	public static DateTime? NextUpcoming(IEnumerable<Alarm> alarms)
	{
		DateTime? result = null;
		foreach (Alarm alarm in alarms)
		{
			if (alarm.Enabled && alarm.NextDue.HasValue && (!result.HasValue || alarm.NextDue.Value < result.Value))
			{
				result = alarm.NextDue;
			}
		}
		return result;
	}

	public static ProcessResult Process(IEnumerable<Alarm> alarms, DateTime now)
	{
		ProcessResult processResult = new ProcessResult();
		foreach (Alarm alarm in alarms)
		{
			if (!alarm.Enabled)
			{
				if (alarm.NextDue.HasValue)
				{
					alarm.NextDue = null;
					processResult.Changed = true;
				}
				continue;
			}
			if (alarm.Date.HasValue)
			{
				DateTime dateTime = DueFor(alarm);
				if (alarm.NextDue != dateTime)
				{
					alarm.NextDue = dateTime;
					processResult.Changed = true;
				}
				if (!(dateTime > now))
				{
					alarm.Enabled = false;
					alarm.NextDue = null;
					alarm.LastFired = dateTime;
					processResult.Fired.Add(new FiredAlarm(alarm, dateTime, now - dateTime > MissedThreshold));
					processResult.Changed = true;
				}
				continue;
			}
			int days = ActiveMask(alarm);
			DateTime dateTime2 = NextOccurrence(alarm.Hour, alarm.Minute, now, days);
			if (!alarm.NextDue.HasValue)
			{
				alarm.NextDue = dateTime2;
				processResult.Changed = true;
			}
			else if (alarm.NextDue.Value > dateTime2)
			{
				DateTime dateTime3 = dateTime2;
				if (alarm.LastFired.HasValue && alarm.LastFired.Value >= dateTime3.AddMinutes(-1.0))
				{
					dateTime3 = NextOccurrence(alarm.Hour, alarm.Minute, dateTime3, days);
				}
				if (dateTime3 != alarm.NextDue.Value)
				{
					alarm.NextDue = dateTime3;
					processResult.Changed = true;
				}
			}
			DateTime value = alarm.NextDue.Value;
			if (value > now)
			{
				continue;
			}
			DateTime dateTime4 = value;
			if (alarm.Days != 0 && alarm.Recurring)
			{
				DateTime? dateTime5 = PreviousOccurrence(alarm.Hour, alarm.Minute, now, days);
				if (dateTime5.HasValue && dateTime5.Value > dateTime4)
				{
					dateTime4 = dateTime5.Value;
				}
				alarm.NextDue = dateTime2;
			}
			else if (alarm.Days != 0)
			{
				int num = alarm.Remaining & 0x7F;
				DateTime dateTime6 = value;
				while (true)
				{
					num &= ~Alarm.Bit(dateTime6.DayOfWeek);
					dateTime4 = dateTime6;
					if (num == 0)
					{
						alarm.Enabled = false;
						alarm.NextDue = null;
						break;
					}
					DateTime dateTime7 = NextOccurrence(alarm.Hour, alarm.Minute, dateTime6, num);
					if (dateTime7 > now)
					{
						alarm.NextDue = dateTime7;
						break;
					}
					dateTime6 = dateTime7;
				}
				alarm.Remaining = num;
			}
			else
			{
				alarm.Enabled = false;
				alarm.NextDue = null;
			}
			alarm.LastFired = dateTime4;
			processResult.Fired.Add(new FiredAlarm(alarm, dateTime4, now - dateTime4 > MissedThreshold));
			processResult.Changed = true;
		}
		return processResult;
	}
}
