using System;
using System.Threading;

namespace Alarmia.Services;

public sealed class SingleInstance : IDisposable
{
	private const string MutexName = "Local\\Alarmia.Instance.Mutex";

	private const string EventName = "Local\\Alarmia.Instance.Show";

	private Mutex? _mutex;

	private EventWaitHandle? _showEvent;

	private readonly ManualResetEvent _stop = new ManualResetEvent(initialState: false);

	private bool _owner;

	public bool TryAcquire()
	{
		_showEvent = new EventWaitHandle(initialState: false, EventResetMode.AutoReset, "Local\\Alarmia.Instance.Show");
		_mutex = new Mutex(initiallyOwned: true, "Local\\Alarmia.Instance.Mutex", out var createdNew);
		_owner = createdNew;
		return createdNew;
	}

	public void SignalExisting()
	{
		try
		{
			_showEvent?.Set();
		}
		catch
		{
		}
	}

	public void ListenForShow(Action onShow)
	{
		EventWaitHandle show = _showEvent;
		if (show == null)
		{
			return;
		}
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				WaitHandle[] waitHandles = new WaitHandle[2] { show, _stop };
				while (WaitHandle.WaitAny(waitHandles) == 0)
				{
					try
					{
						onShow();
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
		});
		thread.IsBackground = true;
		thread.Name = "Alarmia.SingleInstance";
		thread.Start();
	}

	public void Dispose()
	{
		try
		{
			_stop.Set();
		}
		catch
		{
		}
		try
		{
			if (_owner)
			{
				_mutex?.ReleaseMutex();
			}
		}
		catch
		{
		}
		_owner = false;
	}
}
