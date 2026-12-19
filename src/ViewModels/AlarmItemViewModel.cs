using System;
using System.ComponentModel;
using Alarmia.Core;

namespace Alarmia.ViewModels;

public sealed class AlarmItemViewModel : INotifyPropertyChanged
{
	public Alarm Model { get; }

	public string TimeText => Model.Hour.ToString("D2") + ":" + Model.Minute.ToString("D2");

	public string Title
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Model.Name))
			{
				return Model.Name;
			}
			return Loc.T("alarm_default_name");
		}
	}

	public string Subtitle => Title + "  ·  " + (Model.Date.HasValue ? Loc.DateText(Model.Date.Value) : Loc.DaysText(Model.Days, Model.Recurring));

	public string Caption
	{
		get
		{
			if (!Model.Enabled || !Model.NextDue.HasValue)
			{
				return "";
			}
			return Loc.F("in_span", Loc.Until(DateTime.Now, Model.NextDue.Value));
		}
	}

	public bool Enabled
	{
		get
		{
			return Model.Enabled;
		}
		set
		{
			if (Model.Enabled != value)
			{
				Model.Enabled = value;
				this.EnabledToggled?.Invoke(this);
				Refresh();
			}
		}
	}

	public event Action<AlarmItemViewModel>? EnabledToggled;

	public event PropertyChangedEventHandler? PropertyChanged;

	public AlarmItemViewModel(Alarm model)
	{
		Model = model;
	}

	public void Refresh()
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
	}
}
