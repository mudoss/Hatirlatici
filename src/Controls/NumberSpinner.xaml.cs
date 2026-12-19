using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Alarmia.Controls;

public partial class NumberSpinner : UserControl
{
	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(int), typeof(NumberSpinner), new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged));


	public string Caption
	{
		get
		{
			return CaptionText.Text;
		}
		set
		{
			CaptionText.Text = value;
		}
	}

	public int Minimum { get; set; }

	public int Maximum { get; set; } = 59;

	public int Value
	{
		get
		{
			return (int)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public event EventHandler? ValueChanged;

	public NumberSpinner()
	{
		InitializeComponent();
		Box.Text = Value.ToString("D2");
		base.PreviewMouseWheel += delegate(object _, MouseWheelEventArgs e)
		{
			Step((e.Delta > 0) ? 1 : (-1));
			e.Handled = true;
		};
	}

	private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumberSpinner numberSpinner = (NumberSpinner)d;
		if (numberSpinner.Box != null)
		{
			int num = (int)e.OldValue;
			int num2 = (int)e.NewValue;
			numberSpinner.Box.Text = num2.ToString("D2");
			int direction = ((num2 > num) ? 1 : (-1));
			if (num == numberSpinner.Maximum && num2 == numberSpinner.Minimum)
			{
				direction = 1;
			}
			else if (num == numberSpinner.Minimum && num2 == numberSpinner.Maximum)
			{
				direction = -1;
			}
			numberSpinner.AnimateDigits(direction);
			numberSpinner.ValueChanged?.Invoke(numberSpinner, EventArgs.Empty);
		}
	}

	private void AnimateDigits(int direction)
	{
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(180.0);
		DoubleAnimation animation = new DoubleAnimation(direction * 20, 0.0, timeSpan)
		{
			EasingFunction = new CubicEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		DigitShift.BeginAnimation(TranslateTransform.YProperty, animation);
		Box.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.15, 1.0, timeSpan));
	}

	public void Commit()
	{
		if (int.TryParse(Box.Text, out var result))
		{
			Value = Math.Clamp(result, Minimum, Maximum);
		}
		Box.Text = Value.ToString("D2");
	}

	private void Step(int delta)
	{
		int num = Maximum - Minimum + 1;
		int num2 = ((Value - Minimum + delta) % num + num) % num;
		Value = num2 + Minimum;
	}

	private void UpButton_Click(object sender, RoutedEventArgs e)
	{
		Step(1);
	}

	private void DownButton_Click(object sender, RoutedEventArgs e)
	{
		Step(-1);
	}

	private void Box_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = !e.Text.All(char.IsDigit);
	}

	private void Box_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		switch (e.Key)
		{
		case Key.Up:
			Commit();
			Step(1);
			e.Handled = true;
			break;
		case Key.Down:
			Commit();
			Step(-1);
			e.Handled = true;
			break;
		case Key.Space:
			e.Handled = true;
			break;
		}
	}

	private void Box_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (!Box.IsKeyboardFocusWithin)
		{
			e.Handled = true;
			Box.Focus();
		}
	}

	private void Box_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		Box.SelectAll();
	}

	private void Box_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		Commit();
	}
}
