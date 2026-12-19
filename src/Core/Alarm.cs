using System;

namespace Alarmia.Core;

public sealed class Alarm
{
	public const int AllDays = 127;

	public const int CurrentSchema = 2;

	public Guid Id { get; set; } = Guid.NewGuid();

	public string Name { get; set; } = "";

	public int Hour { get; set; }

	public int Minute { get; set; }

	public bool Enabled { get; set; } = true;

	public RepeatMode Repeat { get; set; }

	public int Days { get; set; }

	public bool Recurring { get; set; }

	public int Remaining { get; set; }

	public DateTime? Date { get; set; }

	public DateTime? NextDue { get; set; }

	public DateTime? LastFired { get; set; }

	public int Schema { get; set; }

	public static int Bit(DayOfWeek day)
	{
		return 1 << (int)day;
	}

	public void SetDate(DateTime date)
	{
		Date = DateTime.SpecifyKind(date.Date, DateTimeKind.Unspecified);
		Days = 0;
		Recurring = false;
		Remaining = 0;
		Repeat = RepeatMode.Once;
		Schema = 2;
	}

	public void SetDays(int days, bool recurring)
	{
		Date = null;
		Days = days & 0x7F;
		Recurring = recurring && Days != 0;
		Remaining = ((!Recurring) ? Days : 0);
		Repeat = (Recurring ? RepeatMode.Daily : RepeatMode.Once);
		Schema = 2;
	}

	public void Sanitize()
	{
		if (Hour < 0 || Hour > 23)
		{
			Hour = Math.Clamp(Hour, 0, 23);
		}
		if (Minute < 0 || Minute > 59)
		{
			Minute = Math.Clamp(Minute, 0, 59);
		}
		if (!Enum.IsDefined(typeof(RepeatMode), Repeat))
		{
			Repeat = RepeatMode.Once;
		}
		Days &= 127;
		Remaining &= 127;
		if (Schema < 2)
		{
			if (Days == 0 && Repeat == RepeatMode.Daily)
			{
				Days = 127;
			}
			if (Days != 0)
			{
				Recurring = true;
			}
			Schema = 2;
		}
		if (Date.HasValue)
		{
			Date = DateTime.SpecifyKind(Date.Value.Date, DateTimeKind.Unspecified);
			Days = 0;
		}
		if (Days == 0)
		{
			Recurring = false;
		}
		if (Recurring)
		{
			Remaining = 0;
		}
		else if (Days != 0 && Enabled && Remaining == 0)
		{
			Remaining = Days;
		}
		Repeat = (Recurring ? RepeatMode.Daily : RepeatMode.Once);
		Name = (Name ?? "").Trim();
		if (Name.Length > 60)
		{
			Name = Name.Substring(0, 60);
		}
		if (NextDue.HasValue)
		{
			NextDue = DateTime.SpecifyKind(NextDue.Value, DateTimeKind.Unspecified);
		}
		if (LastFired.HasValue)
		{
			LastFired = DateTime.SpecifyKind(LastFired.Value, DateTimeKind.Unspecified);
		}
	}
}
