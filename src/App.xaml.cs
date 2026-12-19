using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using Alarmia.Core;
using Alarmia.Services;
using Microsoft.Win32;

namespace Alarmia;

public partial class App : Application
{
	private SingleInstance? _single;

	private TrayService? _tray;

	private MainWindow? _main;

	private SettingsStore? _settingsStore;

	private DispatcherTimer? _resumeTimer;

	private bool _cleanedUp;

	public static App Instance => (App)Application.Current;

	public bool IsExiting { get; private set; }

	public AppSettings Settings { get; private set; } = new AppSettings();

	public AlarmEngine Engine { get; private set; }

	public event Action? SettingsChanged;

	protected override void OnStartup(StartupEventArgs e)
	{
		base.OnStartup(e);
		base.ShutdownMode = ShutdownMode.OnExplicitShutdown;
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(Environment.ProcessPath ?? "");
		if (e.Args.Any((string a) => string.Equals(a, "--uninstall", StringComparison.OrdinalIgnoreCase)))
		{
			Installer.Uninstall();
			Shutdown();
			return;
		}
		if (e.Args.Any((string a) => string.Equals(a, "--install", StringComparison.OrdinalIgnoreCase)) || fileNameWithoutExtension.IndexOf("setup", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			Installer.Install();
			Shutdown();
			return;
		}
		_single = new SingleInstance();
		if (!_single.TryAcquire())
		{
			_single.SignalExisting();
			Shutdown();
			return;
		}
		string directory = AppPaths.EnsureDataDirectory();
		Log.Init(directory);
		base.DispatcherUnhandledException += delegate(object _, DispatcherUnhandledExceptionEventArgs args)
		{
			Log.Write("Unhandled UI exception", args.Exception);
			args.Handled = true;
		};
		AppDomain.CurrentDomain.UnhandledException += delegate(object _, UnhandledExceptionEventArgs args)
		{
			Log.Write("Unhandled exception: " + args.ExceptionObject);
		};
		base.SessionEnding += delegate
		{
			IsExiting = true;
		};
		_settingsStore = new SettingsStore(directory);
		Settings = _settingsStore.Load();
		Loc.SetLanguage(Settings.Language);
		SystemAccent.StartWatching();
		ThemeService.Apply(Settings);
		ToastService.Initialize(EnsureIconFile(directory));
		AlarmStore alarmStore = new AlarmStore(directory);
		Engine = new AlarmEngine(alarmStore);
		Engine.Load();
		bool loadFailed = alarmStore.LoadFailed;
		Engine.AlarmFired += OnAlarmFired;
		if (Settings.ShowTrayIcon)
		{
			EnsureTray();
		}
		_single.ListenForShow(delegate
		{
			base.Dispatcher.BeginInvoke(new Action(ShowMainWindow));
		});
		StartupService.RefreshIfEnabled();
		SystemEvents.TimeChanged += OnTimeChanged;
		SystemEvents.PowerModeChanged += OnPowerModeChanged;
		SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
		SystemAccent.Changed += OnAccentChanged;
		Loc.LanguageChanged += delegate
		{
			Engine.RefreshAll();
		};
		Engine.Start();
		bool flag = e.Args.Any((string a) => string.Equals(a, "--background", StringComparison.OrdinalIgnoreCase));
		if (!flag)
		{
			ShowMainWindow();
		}
		if (loadFailed)
		{
			Log.Write("Stored alarm data was damaged and has been recovered or reset.");
			if (!flag)
			{
				MessageBox.Show(_main, Loc.T("data_damaged"), "Hatırlatıcı", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
	}

	public void ShowMainWindow()
	{
		if (!IsExiting)
		{
			if (_main == null)
			{
				_main = new MainWindow(Engine);
			}
			_main.ShowAndActivate();
		}
	}

	private void EnsureTray()
	{
		if (_tray == null)
		{
			_tray = new TrayService();
			_tray.OpenRequested += ShowMainWindow;
			_tray.ExitRequested += delegate
			{
				base.Dispatcher.BeginInvoke(new Action(ExitApplication));
			};
		}
	}

	public void SetTrayIconVisible(bool visible)
	{
		ChangeSettings(delegate(AppSettings s)
		{
			s.ShowTrayIcon = visible;
		});
		if (visible)
		{
			EnsureTray();
			return;
		}
		_tray?.Dispose();
		_tray = null;
	}

	public void MarkBackgroundHintShown()
	{
		ChangeSettings(delegate(AppSettings s)
		{
			s.BackgroundHintShown = true;
		});
	}

	private void OnAlarmFired(FiredAlarm fired)
	{
		string title = (string.IsNullOrWhiteSpace(fired.Alarm.Name) ? Loc.T("alarm_default_name") : fired.Alarm.Name);
		string text = fired.ScheduledFor.ToString("HH:mm", CultureInfo.InvariantCulture);
		string body = (fired.Missed ? Loc.F("toast_missed", text) : Loc.F("toast_scheduled", text));
		string text2 = ToastService.ShowAlarm(title, body, fired.Alarm.Id);
		if (text2 != null)
		{
			Log.Write("Alarm toast problem: " + text2);
			_tray?.ShowFallback(title, body);
		}
	}

	public string? SendTestNotification()
	{
		return ToastService.ShowTest();
	}

	public void SetWindowStyle(string style)
	{
		ChangeSettings(delegate(AppSettings s)
		{
			s.WindowStyle = style;
		});
	}

	public void SetTheme(string theme)
	{
		ChangeSettings(delegate(AppSettings s)
		{
			s.Theme = theme;
		});
	}

	public void SetLanguage(string language)
	{
		ChangeSettings(delegate(AppSettings s)
		{
			s.Language = language;
		});
		Loc.SetLanguage(language);
		this.SettingsChanged?.Invoke();
	}

	private void ChangeSettings(Action<AppSettings> change)
	{
		change(Settings);
		Settings.Sanitize();
		_settingsStore?.Save(Settings);
		ThemeService.Apply(Settings);
		this.SettingsChanged?.Invoke();
	}

	private void OnTimeChanged(object? sender, EventArgs e)
	{
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			Engine.OnClockChanged();
		});
	}

	private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
	{
		if (e.Mode != PowerModes.Resume)
		{
			return;
		}
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			Engine.OnClockChanged();
			_resumeTimer?.Stop();
			_resumeTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromSeconds(8.0)
			};
			_resumeTimer.Tick += delegate
			{
				_resumeTimer?.Stop();
				Engine.OnClockChanged();
			};
			_resumeTimer.Start();
		});
	}

	private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
	{
		ReapplyTheme();
	}

	private void OnAccentChanged()
	{
		ReapplyTheme();
	}

	private void ReapplyTheme()
	{
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			if (!IsExiting)
			{
				ThemeService.Apply(Settings);
			}
		});
	}

	public void ExitApplication()
	{
		if (!IsExiting || !_cleanedUp)
		{
			IsExiting = true;
			Cleanup();
			_main?.Close();
			Shutdown();
		}
	}

	protected override void OnExit(ExitEventArgs e)
	{
		IsExiting = true;
		Cleanup();
		base.OnExit(e);
	}

	private void Cleanup()
	{
		if (_cleanedUp)
		{
			return;
		}
		_cleanedUp = true;
		try
		{
			Engine?.Stop();
		}
		catch
		{
		}
		try
		{
			_resumeTimer?.Stop();
		}
		catch
		{
		}
		SystemEvents.TimeChanged -= OnTimeChanged;
		SystemEvents.PowerModeChanged -= OnPowerModeChanged;
		SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
		SystemAccent.Changed -= OnAccentChanged;
		try
		{
			_tray?.Dispose();
		}
		catch
		{
		}
		try
		{
			_single?.Dispose();
		}
		catch
		{
		}
	}

	private static string EnsureIconFile(string directory)
	{
		string text = Path.Combine(directory, "icon.png");
		try
		{
			Directory.CreateDirectory(directory);
			using Stream stream = Application.GetResourceStream(new Uri("pack://application:,,,/Assets/alarmia.png")).Stream;
			using FileStream destination = File.Create(text);
			stream.CopyTo(destination);
		}
		catch (Exception ex)
		{
			Log.Write("Could not write icon file", ex);
		}
		return text;
	}
}
