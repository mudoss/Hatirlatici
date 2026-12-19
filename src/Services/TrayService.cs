using System;
using System.Drawing;
using System.IO;
using System.Windows;
using System.Windows.Forms;
using Alarmia.Core;

namespace Alarmia.Services;

public sealed class TrayService : IDisposable
{
	private readonly NotifyIcon _icon;

	private readonly ContextMenuStrip _menu;

	private readonly ToolStripMenuItem _open;

	private readonly ToolStripMenuItem _exit;

	public event Action? OpenRequested;

	public event Action? ExitRequested;

	public TrayService()
	{
		_open = new ToolStripMenuItem();
		_open.Font = new Font(_open.Font, System.Drawing.FontStyle.Bold);
		_open.Click += delegate
		{
			this.OpenRequested?.Invoke();
		};
		_exit = new ToolStripMenuItem();
		_exit.Click += delegate
		{
			this.ExitRequested?.Invoke();
		};
		_menu = new ContextMenuStrip();
		_menu.Items.Add(_open);
		_menu.Items.Add(_exit);
		_icon = new NotifyIcon
		{
			Icon = LoadIcon(),
			Text = "Hatırlatıcı",
			ContextMenuStrip = _menu,
			Visible = true
		};
		_icon.MouseClick += delegate(object? _, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.OpenRequested?.Invoke();
			}
		};
		ApplyLanguage();
		Loc.LanguageChanged += ApplyLanguage;
	}

	private static Icon LoadIcon()
	{
		using Stream stream = System.Windows.Application.GetResourceStream(new Uri("pack://application:,,,/Assets/alarmia.ico")).Stream;
		return new Icon(stream, SystemInformation.SmallIconSize);
	}

	private void ApplyLanguage()
	{
		_open.Text = Loc.T("tray_open");
		_exit.Text = Loc.T("tray_exit");
	}

	public void ShowFallback(string title, string body)
	{
		try
		{
			_icon.ShowBalloonTip(10000, title, body, ToolTipIcon.Warning);
		}
		catch (Exception ex)
		{
			Log.Write("Balloon fallback failed", ex);
		}
	}

	public void Dispose()
	{
		Loc.LanguageChanged -= ApplyLanguage;
		try
		{
			_icon.Visible = false;
			_icon.Dispose();
			_menu.Dispose();
		}
		catch
		{
		}
	}
}
