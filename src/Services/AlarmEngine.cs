using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Threading;
using Alarmia.Core;
using Alarmia.ViewModels;

namespace Alarmia.Services;

public sealed class AlarmEngine
{
	private readonly AlarmStore _store;

	private readonly List<Alarm> _alarms = new List<Alarm>();

	private readonly DispatcherTimer _timer;

	private int _lastRefreshMinute = -1;

	public ObservableCollection<AlarmItemViewModel> Items { get; } = new ObservableCollection<AlarmItemViewModel>();

	public event Action<FiredAlarm>? AlarmFired;

	public event Action? ScheduleChanged;

	public AlarmEngine(AlarmStore store)
	{
		_store = store;
		_timer = new DispatcherTimer(DispatcherPriority.Normal, Dispatcher.CurrentDispatcher)
		{
			Interval = TimeSpan.FromSeconds(1.0)
		};
		_timer.Tick += delegate
		{
			Tick();
		};
	}

	public DateTime? NextUpcoming()
	{
		return AlarmScheduler.NextUpcoming(_alarms);
	}

	public void Load()
	{
		_alarms.Clear();
		Items.Clear();
		foreach (Alarm item in _store.Load())
		{
			_alarms.Add(item);
			Items.Add(CreateViewModel(item));
		}
		Resort();
	}

	public void Start()
	{
		Tick();
		_timer.Start();
	}

	public void Stop()
	{
		_timer.Stop();
	}

	public void Add(string name, int hour, int minute, int days, bool recurring, DateTime? date = null)
	{
		Alarm alarm = new Alarm
		{
			Name = name,
			Hour = hour,
			Minute = minute,
			Enabled = true
		};
		if (date.HasValue)
		{
			alarm.SetDate(date.Value);
		}
		else
		{
			alarm.SetDays(days, recurring);
		}
		AlarmScheduler.Arm(alarm, DateTime.Now);
		_alarms.Add(alarm);
		Items.Add(CreateViewModel(alarm));
		Resort();
		Save();
		RefreshAll();
	}

	public void Update(AlarmItemViewModel vm, string name, int hour, int minute, int days, bool recurring, DateTime? date = null)
	{
		Alarm model = vm.Model;
		model.Name = name;
		model.Hour = hour;
		model.Minute = minute;
		if (date.HasValue)
		{
			model.SetDate(date.Value);
		}
		else
		{
			model.SetDays(days, recurring);
		}
		model.Enabled = true;
		AlarmScheduler.Arm(model, DateTime.Now);
		Resort();
		Save();
		RefreshAll();
	}

	public void Remove(AlarmItemViewModel vm)
	{
		_alarms.Remove(vm.Model);
		Items.Remove(vm);
		Save();
		RefreshAll();
	}

	public void Tick()
	{
		DateTime now = DateTime.Now;
		ProcessResult processResult = AlarmScheduler.Process(_alarms, now);
		if (processResult.Changed)
		{
			Save();
		}
		foreach (FiredAlarm item in processResult.Fired)
		{
			try
			{
				this.AlarmFired?.Invoke(item);
			}
			catch (Exception ex)
			{
				Log.Write("AlarmFired handler failed", ex);
			}
		}
		if (processResult.Changed || now.Minute != _lastRefreshMinute)
		{
			_lastRefreshMinute = now.Minute;
			RefreshAll();
		}
	}

	public void OnClockChanged()
	{
		_lastRefreshMinute = -1;
		Tick();
	}

	private AlarmItemViewModel CreateViewModel(Alarm alarm)
	{
		AlarmItemViewModel alarmItemViewModel = new AlarmItemViewModel(alarm);
		alarmItemViewModel.EnabledToggled += OnEnabledToggled;
		return alarmItemViewModel;
	}

	private void OnEnabledToggled(AlarmItemViewModel vm)
	{
		AlarmScheduler.Arm(vm.Model, DateTime.Now);
		Save();
		RefreshAll();
	}

	public void RefreshAll()
	{
		foreach (AlarmItemViewModel item in Items)
		{
			item.Refresh();
		}
		this.ScheduleChanged?.Invoke();
	}

	private void Resort()
	{
		List<AlarmItemViewModel> list = (from v in Items
			orderby v.Model.Hour, v.Model.Minute, v.Title
			select v).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			int num2 = Items.IndexOf(list[num]);
			if (num2 != num)
			{
				Items.Move(num2, num);
			}
		}
	}

	private void Save()
	{
		try
		{
			_store.Save(_alarms);
		}
		catch (Exception ex)
		{
			Log.Write("Could not save alarms", ex);
		}
	}
}
