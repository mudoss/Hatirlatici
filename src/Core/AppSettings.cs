namespace Alarmia.Core;

public sealed class AppSettings
{
	public string Language { get; set; } = "auto";

	public string Theme { get; set; } = "dark";

	public string WindowStyle { get; set; } = "auto";

	public bool ShowTrayIcon { get; set; }

	public bool BackgroundHintShown { get; set; }

	public void Sanitize()
	{
		if (Language != "en" && Language != "tr")
		{
			Language = "auto";
		}
		if (Theme != "light" && Theme != "system")
		{
			Theme = "dark";
		}
		if (WindowStyle != "win10" && WindowStyle != "win11")
		{
			WindowStyle = "auto";
		}
	}
}
