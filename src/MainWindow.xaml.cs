using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using Alarmia.Controls;
using Alarmia.Core;
using Alarmia.Services;
using Alarmia.ViewModels;

namespace Alarmia;

public partial class MainWindow : Window
{
	private readonly AlarmEngine _engine;

	private AlarmItemViewModel? _editing;

	private readonly ToggleButton[] _dayChips = new ToggleButton[7];


	private void BuildDayChips()
	{
		int[] array = new int[7] { 1, 2, 3, 4, 5, 6, 0 };
		foreach (int num in array)
		{
			ToggleButton toggleButton = new ToggleButton
			{
				Style = (Style)FindResource("DayChip"),
				Tag = num,
				Margin = new Thickness(2.0)
			};
			toggleButton.Click += delegate
			{
				UpdatePreview();
			};
			_dayChips[num] = toggleButton;
			DayPanel.Children.Add(toggleButton);
		}
	}

	private void UpdatePreview()
	{
		DateTime now = DateTime.Now;
		if (ModeDate.IsChecked == true)
		{
			DateTime selectedDate = MonthPick.SelectedDate;
			DateTime dateTime = new DateTime(selectedDate.Year, selectedDate.Month, selectedDate.Day, HourSpinner.Value, MinuteSpinner.Value, 0);
			if (dateTime <= now)
			{
				EditorPreview.Text = Loc.T("preview_past");
				EditorPreview.SetResourceReference(TextBlock.ForegroundProperty, "DangerBrush");
				SaveButton.IsEnabled = false;
				return;
			}
			EditorPreview.Text = Loc.F("preview", Loc.Until(now, dateTime));
		}
		else
		{
			int num = ReadDays();
			if (RepeatToggle.IsChecked == true && num == 0)
			{
				num = 127;
			}
			DateTime target = AlarmScheduler.NextOccurrence(HourSpinner.Value, MinuteSpinner.Value, now, num);
			EditorPreview.Text = Loc.F("preview", Loc.Until(now, target));
		}
		EditorPreview.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
		SaveButton.IsEnabled = true;
	}

	private void ApplyMode()
	{
		bool valueOrDefault = ModeDate.IsChecked == true;
		DaysPanel.Visibility = (valueOrDefault ? Visibility.Collapsed : Visibility.Visible);
		DatePanel.Visibility = ((!valueOrDefault) ? Visibility.Collapsed : Visibility.Visible);
		RepeatPanel.Visibility = (valueOrDefault ? Visibility.Collapsed : Visibility.Visible);
		UpdatePreview();
	}

	private void Mode_Click(object sender, RoutedEventArgs e)
	{
		ApplyMode();
	}

	private void RepeatToggle_Click(object sender, RoutedEventArgs e)
	{
		UpdatePreview();
	}

	private int ReadDays()
	{
		int num = 0;
		ToggleButton[] dayChips = _dayChips;
		foreach (ToggleButton toggleButton in dayChips)
		{
			if (toggleButton.IsChecked == true)
			{
				num |= 1 << (int)toggleButton.Tag;
			}
		}
		return num;
	}

	public MainWindow(AlarmEngine engine)
	{
		_engine = engine;
		InitializeComponent();
		base.Height = Math.Min(base.Height, SystemParameters.WorkArea.Height - 16.0);
		AlarmList.ItemsSource = _engine.Items;
		_engine.ScheduleChanged += UpdateHeader;
		Loc.LanguageChanged += ApplyLanguage;
		App.Instance.SettingsChanged += SyncSettingsUi;
		BuildDayChips();
		MonthPick.SelectedDateChanged += delegate
		{
			UpdatePreview();
		};
		HourSpinner.ValueChanged += delegate
		{
			UpdatePreview();
		};
		MinuteSpinner.ValueChanged += delegate
		{
			UpdatePreview();
		};
		ApplyLanguage();
		SyncSettingsUi();
		UpdateHeader();
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		if (!App.Instance.IsExiting)
		{
			e.Cancel = true;
			CloseEditor();
			SettingsOverlay.Visibility = Visibility.Collapsed;
			Hide();
			AppSettings settings = App.Instance.Settings;
			if (!settings.ShowTrayIcon && !settings.BackgroundHintShown)
			{
				App.Instance.MarkBackgroundHintShown();
				ToastService.ShowInfo(Loc.T("bg_title"), Loc.T("bg_body"));
			}
		}
		base.OnClosing(e);
	}

	protected override void OnClosed(EventArgs e)
	{
		_engine.ScheduleChanged -= UpdateHeader;
		Loc.LanguageChanged -= ApplyLanguage;
		App.Instance.SettingsChanged -= SyncSettingsUi;
		base.OnClosed(e);
	}

	protected override void OnPreviewKeyDown(KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			if (SettingsOverlay.Visibility == Visibility.Visible)
			{
				SettingsOverlay.Visibility = Visibility.Collapsed;
				e.Handled = true;
			}
			else if (EditorOverlay.Visibility == Visibility.Visible)
			{
				CloseEditor();
				e.Handled = true;
			}
		}
		base.OnPreviewKeyDown(e);
	}

	public void ShowAndActivate()
	{
		if (!base.IsVisible)
		{
			Show();
		}
		if (base.WindowState == WindowState.Minimized)
		{
			base.WindowState = WindowState.Normal;
		}
		Activate();
		base.Topmost = true;
		base.Topmost = false;
		Focus();
	}

	private void ApplyLanguage()
	{
		HeaderTitle.Text = Loc.T("alarms");
		EmptyTitle.Text = Loc.T("no_alarms");
		StartupLabel.Text = Loc.T("start_with_windows");
		TrayLabel.Text = Loc.T("show_tray");
		SettingsTitle.Text = Loc.T("settings");
		SettingsButton.ToolTip = Loc.T("settings");
		QuitButton.Content = Loc.T("quit");
		SettingsCloseButton.Content = Loc.T("close");
		RepeatToggleLabel.Text = Loc.T("repeat_toggle");
		ModeDays.Content = Loc.T("mode_days");
		ModeDate.Content = Loc.T("mode_date");
		AddButton.Content = BuildAddContent(Loc.T("add_button"));
		AppearanceLabel.Text = Loc.T("menu_appearance");
		StyleWin11.Content = Loc.T("style_win11");
		StyleWin10.Content = Loc.T("style_win10");
		ThemeLabel.Text = Loc.T("menu_theme");
		ThemeDark.Content = Loc.T("theme_dark");
		ThemeLight.Content = Loc.T("theme_light");
		ThemeSystem.Content = Loc.T("theme_system");
		LanguageLabel.Text = Loc.T("menu_language");
		LangAuto.Content = Loc.T("lang_auto");
		LangEn.Content = Loc.T("lang_en");
		LangTr.Content = Loc.T("lang_tr");
		TestButton.Content = Loc.T("test_notification");
		NameLabel.Text = Loc.T("name_label");
		RepeatLabel.Text = Loc.T("repeat_label");
		HourSpinner.Caption = Loc.T("hour_caption");
		MinuteSpinner.Caption = Loc.T("minute_caption");
		UpdatePreview();
		ToggleButton[] dayChips = _dayChips;
		foreach (ToggleButton toggleButton in dayChips)
		{
			toggleButton.Content = Loc.T("day_" + (int)toggleButton.Tag);
		}
		SaveButton.Content = Loc.T("save");
		CancelButton.Content = Loc.T("cancel");
		if (EditorOverlay.Visibility == Visibility.Visible)
		{
			EditorTitle.Text = Loc.T((_editing == null) ? "add_alarm" : "edit_alarm");
		}
		SyncSettingsUi();
		_engine.RefreshAll();
	}

	private static object BuildAddContent(string text)
	{
		return new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Children = 
			{
				(UIElement)new TextBlock
				{
					Text = "+",
					FontSize = 30.0,
					VerticalAlignment = VerticalAlignment.Center,
					Margin = new Thickness(0.0, -3.0, 10.0, 0.0)
				},
				(UIElement)new TextBlock
				{
					Text = text,
					FontSize = 19.0,
					FontWeight = FontWeights.SemiBold,
					VerticalAlignment = VerticalAlignment.Center
				}
			}
		};
	}

	private void UpdateHeader()
	{
		EmptyState.Visibility = ((_engine.Items.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void SyncSettingsUi()
	{
		AppSettings settings = App.Instance.Settings;
		bool flag = ThemeService.ResolveWin11(settings);
		StyleWin11.IsChecked = flag;
		StyleWin10.IsChecked = !flag;
		ThemeDark.IsChecked = settings.Theme == "dark";
		ThemeLight.IsChecked = settings.Theme == "light";
		ThemeSystem.IsChecked = settings.Theme == "system";
		LangAuto.IsChecked = settings.Language == "auto";
		LangEn.IsChecked = settings.Language == "en";
		LangTr.IsChecked = settings.Language == "tr";
	}

	private void StyleRadio_Click(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { Tag: string tag })
		{
			App.Instance.SetWindowStyle(tag);
		}
	}

	private void ThemeRadio_Click(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { Tag: string tag })
		{
			App.Instance.SetTheme(tag);
		}
	}

	private void LanguageRadio_Click(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { Tag: string tag })
		{
			App.Instance.SetLanguage(tag);
		}
	}

	private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ButtonState == MouseButtonState.Pressed)
		{
			try
			{
				DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		}
	}

	private void MinButton_Click(object sender, RoutedEventArgs e)
	{
		base.WindowState = WindowState.Minimized;
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void Card_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: AlarmItemViewModel dataContext })
		{
			OpenEditor(dataContext);
		}
	}

	private void DeleteButton_Click(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: AlarmItemViewModel dataContext })
		{
			_engine.Remove(dataContext);
		}
	}

	private void AddButton_Click(object sender, RoutedEventArgs e)
	{
		OpenEditor(null);
	}

	private void TestButton_Click(object sender, RoutedEventArgs e)
	{
		string text = App.Instance.SendTestNotification();
		if (text != null)
		{
			MessageBox.Show(this, text, "Hatırlatıcı", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void SettingsButton_Click(object sender, RoutedEventArgs e)
	{
		SyncSettingsUi();
		StartupToggle.IsChecked = StartupService.IsEnabled();
		TrayToggle.IsChecked = App.Instance.Settings.ShowTrayIcon;
		SettingsOverlay.Visibility = Visibility.Visible;
	}

	private void SettingsCloseButton_Click(object sender, RoutedEventArgs e)
	{
		SettingsOverlay.Visibility = Visibility.Collapsed;
	}

	private void TrayToggle_Click(object sender, RoutedEventArgs e)
	{
		App.Instance.SetTrayIconVisible(TrayToggle.IsChecked == true);
	}

	private void QuitButton_Click(object sender, RoutedEventArgs e)
	{
		QuitApplication();
	}

	private static void QuitApplication()
	{
		Application.Current.Dispatcher.BeginInvoke(new Action(App.Instance.ExitApplication));
	}

	private void StartupToggle_Click(object sender, RoutedEventArgs e)
	{
		bool valueOrDefault = StartupToggle.IsChecked == true;
		try
		{
			StartupService.Set(valueOrDefault);
		}
		catch (Exception ex)
		{
			Log.Write("Changing autostart failed", ex);
			StartupToggle.IsChecked = !valueOrDefault;
			MessageBox.Show(this, Loc.F("startup_failed", ex.Message), "Hatırlatıcı", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void OpenEditor(AlarmItemViewModel? vm)
	{
		_editing = vm;
		EditorTitle.Text = Loc.T((vm == null) ? "add_alarm" : "edit_alarm");
		DateTime now = DateTime.Now;
		HourSpinner.Value = vm?.Model.Hour ?? now.Hour;
		MinuteSpinner.Value = vm?.Model.Minute ?? now.Minute;
		NameBox.Text = vm?.Model.Name ?? "";
		int num = vm?.Model.Days ?? 0;
		ToggleButton[] dayChips = _dayChips;
		foreach (ToggleButton toggleButton in dayChips)
		{
			toggleButton.IsChecked = (num & (1 << (int)toggleButton.Tag)) != 0;
		}
		RepeatToggle.IsChecked = vm?.Model.Recurring ?? false;
		bool flag = vm?.Model.Date.HasValue ?? false;
		ModeDate.IsChecked = flag;
		ModeDays.IsChecked = !flag;
		MonthPick.SetDate(flag ? vm.Model.Date.Value : DateTime.Today);
		EditorOverlay.Visibility = Visibility.Visible;
		ApplyMode();
		ColonText.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(1.0, 0.25, TimeSpan.FromMilliseconds(900.0))
		{
			AutoReverse = true,
			RepeatBehavior = RepeatBehavior.Forever,
			EasingFunction = new SineEase
			{
				EasingMode = EasingMode.EaseInOut
			}
		});
	}

	private void CloseEditor()
	{
		ColonText.BeginAnimation(UIElement.OpacityProperty, null);
		EditorOverlay.Visibility = Visibility.Collapsed;
		_editing = null;
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e)
	{
		CloseEditor();
	}

	private void SaveButton_Click(object sender, RoutedEventArgs e)
	{
		SaveEditor();
	}

	private void NameBox_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return && SaveButton.IsEnabled)
		{
			SaveEditor();
			e.Handled = true;
		}
	}

	private void SaveEditor()
	{
		HourSpinner.Commit();
		MinuteSpinner.Commit();
		string name = NameBox.Text.Trim();
		DateTime? date = ((ModeDate.IsChecked == true) ? new DateTime?(MonthPick.SelectedDate) : ((DateTime?)null));
		int num = ((!date.HasValue) ? ReadDays() : 0);
		bool flag = !date.HasValue && RepeatToggle.IsChecked == true;
		if (flag && num == 0)
		{
			num = 127;
		}
		if (!date.HasValue || !(new DateTime(date.Value.Year, date.Value.Month, date.Value.Day, HourSpinner.Value, MinuteSpinner.Value, 0) <= DateTime.Now))
		{
			if (_editing == null)
			{
				_engine.Add(name, HourSpinner.Value, MinuteSpinner.Value, num, flag, date);
			}
			else
			{
				_engine.Update(_editing, name, HourSpinner.Value, MinuteSpinner.Value, num, flag, date);
			}
			CloseEditor();
		}
	}
}
