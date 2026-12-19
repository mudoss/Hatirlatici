using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Alarmia.Core;

namespace Alarmia.Controls;

public sealed class MonthPicker : UserControl
{
	private readonly TextBlock _title = new TextBlock();

	private readonly Button _prev = new Button();

	private readonly Button _next = new Button();

	private readonly UniformGrid _weekdays = new UniformGrid
	{
		Columns = 7
	};

	private readonly UniformGrid _cells = new UniformGrid
	{
		Columns = 7,
		Rows = 6
	};

	private DateTime _month;

	private DateTime _selected;

	public DateTime SelectedDate => _selected;

	public event EventHandler? SelectedDateChanged;

	public MonthPicker()
	{
		_selected = DateTime.Today;
		_month = new DateTime(_selected.Year, _selected.Month, 1);
		Grid grid = new Grid
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		_prev.Style = (Style)FindResource("IconButton");
		_prev.Content = "\ue76b";
		_prev.Click += delegate
		{
			_month = _month.AddMonths(-1);
			Rebuild();
		};
		_next.Style = (Style)FindResource("IconButton");
		_next.Content = "\ue76c";
		_next.Click += delegate
		{
			_month = _month.AddMonths(1);
			Rebuild();
		};
		_title.FontSize = 17.0;
		_title.FontWeight = FontWeights.SemiBold;
		_title.HorizontalAlignment = HorizontalAlignment.Center;
		_title.VerticalAlignment = VerticalAlignment.Center;
		_title.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
		Grid.SetColumn(_title, 1);
		Grid.SetColumn(_next, 2);
		grid.Children.Add(_prev);
		grid.Children.Add(_title);
		grid.Children.Add(_next);
		base.Content = new StackPanel
		{
			Children = 
			{
				(UIElement)grid,
				(UIElement)_weekdays,
				(UIElement)_cells
			}
		};
		Rebuild();
	}

	public void SetDate(DateTime date)
	{
		_selected = date.Date;
		_month = new DateTime(_selected.Year, _selected.Month, 1);
		Rebuild();
	}

	private void Rebuild()
	{
		CultureInfo culture = Loc.Culture;
		DateTime today = DateTime.Today;
		DateTime dateTime = new DateTime(today.Year, today.Month, 1);
		_title.Text = _month.ToString("MMMM yyyy", culture);
		_prev.IsEnabled = _month > dateTime;
		_prev.Opacity = (_prev.IsEnabled ? 1.0 : 0.3);
		_weekdays.Children.Clear();
		for (int i = 0; i < 7; i++)
		{
			TextBlock textBlock = new TextBlock
			{
				Text = culture.DateTimeFormat.GetDayName((DayOfWeek)((i + 1) % 7)),
				FontSize = 13.0,
				FontWeight = FontWeights.SemiBold,
				HorizontalAlignment = HorizontalAlignment.Center,
				TextTrimming = TextTrimming.None
			};
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, "SubTextBrush");
			_weekdays.Children.Add(textBlock);
		}
		_cells.Children.Clear();
		int num = (int)(_month.DayOfWeek + 6) % 7;
		DateTime dateTime2 = _month.AddDays(-num);
		for (int j = 0; j < 42; j++)
		{
			DateTime date = dateTime2.AddDays(j);
			bool flag = date.Month == _month.Month;
			Button button = new Button
			{
				Style = (Style)FindResource("DayCell"),
				Content = date.Day.ToString(CultureInfo.InvariantCulture),
				Margin = new Thickness(1.0),
				IsEnabled = (date >= today)
			};
			if (date == _selected)
			{
				button.SetResourceReference(Control.BackgroundProperty, "AccentBrush");
				button.SetResourceReference(Control.ForegroundProperty, "OnAccentBrush");
			}
			else if (date == today)
			{
				button.SetResourceReference(Control.BorderBrushProperty, "AccentBrush");
			}
			else if (!flag)
			{
				button.SetResourceReference(Control.ForegroundProperty, "SubTextBrush");
			}
			button.Click += delegate
			{
				_selected = date;
				_month = new DateTime(date.Year, date.Month, 1);
				Rebuild();
				this.SelectedDateChanged?.Invoke(this, EventArgs.Empty);
			};
			_cells.Children.Add(button);
		}
	}
}
