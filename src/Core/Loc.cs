using System;
using System.Collections.Generic;
using System.Globalization;

namespace Alarmia.Core;

public static class Loc
{
	private static readonly Dictionary<string, (string En, string Tr)> Strings = new Dictionary<string, (string, string)>
	{
		["alarms"] = ("Reminders", "Hatırlatıcılar"),
		["alarm_default_name"] = ("Reminder", "Hatırlatıcı"),
		["no_alarms"] = ("No reminders yet", "Henüz hatırlatıcı yok"),
		["in_span"] = ("in {0}", "{0} sonra"),
		["repeat_weekdays"] = ("Weekdays", "Hafta içi"),
		["repeat_weekend"] = ("Weekend", "Hafta sonu"),
		["day_0"] = ("Sunday", "Pazar"),
		["day_1"] = ("Monday", "Pazartesi"),
		["day_2"] = ("Tuesday", "Salı"),
		["day_3"] = ("Wednesday", "Çarşamba"),
		["day_4"] = ("Thursday", "Perşembe"),
		["day_5"] = ("Friday", "Cuma"),
		["day_6"] = ("Saturday", "Cumartesi"),
		["repeat_once"] = ("Once", "Bir kez"),
		["repeat_daily"] = ("Every day", "Her gün"),
		["new_alarm"] = ("New alarm", "Yeni alarm"),
		["add_alarm"] = ("New reminder", "Yeni hatırlatıcı"),
		["edit_alarm"] = ("Edit reminder", "Hatırlatıcıyı düzenle"),
		["name_label"] = ("Name", "Ad"),
		["repeat_label"] = ("When", "Ne zaman"),
		["save"] = ("Save", "Kaydet"),
		["cancel"] = ("Cancel", "İptal"),
		["delete"] = ("Delete", "Sil"),
		["test_notification"] = ("Test notification", "Bildirimi test et"),
		["start_with_windows"] = ("Start with Windows", "Windows ile başlat"),
		["menu_appearance"] = ("Appearance", "Görünüm"),
		["style_win11"] = ("Windows 11", "Windows 11"),
		["style_win10"] = ("Windows 10", "Windows 10"),
		["menu_theme"] = ("Theme", "Tema"),
		["theme_dark"] = ("Dark", "Koyu"),
		["theme_light"] = ("Light", "Açık"),
		["theme_system"] = ("Automatic", "Otomatik"),
		["menu_language"] = ("Language", "Dil"),
		["lang_auto"] = ("Automatic", "Otomatik"),
		["lang_en"] = ("English", "English"),
		["lang_tr"] = ("Türkçe", "Türkçe"),
		["setup_done"] = ("Hatırlatıcı has been installed.\n\nShortcuts were added to your desktop and Start menu.", "Hatırlatıcı kuruldu.\n\nMasaüstüne ve Başlat menüsüne kısayol eklendi."),
		["setup_failed"] = ("Setup failed: {0}", "Kurulum başarısız: {0}"),
		["uninstall_data"] = ("Also delete your saved alarms and settings?", "Kayıtlı alarmlar ve ayarlar da silinsin mi?"),
		["uninstall_done"] = ("Hatırlatıcı has been removed.", "Hatırlatıcı kaldırıldı."),
		["hour_caption"] = ("HOUR", "SAAT"),
		["minute_caption"] = ("MINUTE", "DAKİKA"),
		["preview"] = ("Will remind you in {0}", "{0} sonra hatırlatılacak"),
		["add_button"] = ("Add", "Ekle"),
		["mode_days"] = ("Days", "Günler"),
		["mode_date"] = ("Date", "Tarih"),
		["preview_past"] = ("That date and time have already passed", "Bu tarih ve saat geçmiş"),
		["settings"] = ("Settings", "Ayarlar"),
		["show_tray"] = ("Show icon in the system tray", "Sistem tepsisinde simgeyi göster"),
		["quit"] = ("Quit completely", "Tamamen çık"),
		["close"] = ("Close", "Kapat"),
		["bg_title"] = ("Running in the background", "Arka planda çalışıyor"),
		["bg_body"] = ("Your reminders will still be delivered. Start the app again to open this window.", "Hatırlatıcılarınız yine bildirilecek. Bu pencereyi açmak için uygulamayı yeniden başlatın."),
		["repeat_toggle"] = ("Repeat", "Tekrarla"),
		["repeat_weekly"] = ("Every week: {0}", "Her hafta: {0}"),
		["tray_open"] = ("Open", "Aç"),
		["tray_exit"] = ("Exit", "Çıkış"),
		["toast_scheduled"] = ("Scheduled for {0}", "Planlanan saat: {0}"),
		["toast_missed"] = ("Missed alarm – was scheduled for {0}", "Kaçırılan alarm – planlanan saat: {0}"),
		["toast_test_title"] = ("Test notification", "Test bildirimi"),
		["toast_test_body"] = ("Hatırlatıcı notifications and sound are working.", "Hatırlatıcı bildirimleri ve sesi çalışıyor."),
		["toast_failed"] = ("The Windows notification could not be shown: {0}", "Windows bildirimi gösterilemedi: {0}"),
		["toast_disabled"] = ("Windows notifications for Hatırlatıcı are turned off ({0}). Enable them in Windows Settings > System > Notifications.", "Hatırlatıcı için Windows bildirimleri kapalı ({0}). Windows Ayarlar > Sistem > Bildirimler bölümünden açın."),
		["data_damaged"] = ("Your saved alarm file was damaged. Hatırlatıcı kept a copy of it and recovered what it could.", "Kayıtlı alarm dosyanız hasarlıydı. Hatırlatıcı bir kopyasını sakladı ve kurtarabildiklerini geri yükledi."),
		["startup_failed"] = ("Could not change the startup setting: {0}", "Başlangıç ayarı değiştirilemedi: {0}"),
		["unit_day"] = ("day", "gün"),
		["unit_days"] = ("days", "gün"),
		["unit_week"] = ("week", "hafta"),
		["unit_weeks"] = ("weeks", "hafta"),
		["unit_month"] = ("month", "ay"),
		["unit_months"] = ("months", "ay"),
		["unit_year"] = ("year", "yıl"),
		["unit_years"] = ("years", "yıl"),
		["unit_hour"] = ("hour", "saat"),
		["unit_hours"] = ("hours", "saat"),
		["unit_minute"] = ("minute", "dakika"),
		["unit_minutes"] = ("minutes", "dakika"),
		["fmt_lt_min"] = ("less than a minute", "bir dakikadan az")
	};

	private static readonly CultureInfo TurkishCulture = SafeCulture("tr-TR");

	private static readonly CultureInfo EnglishCulture = SafeCulture("en-US");

	public static string Language { get; private set; } = "en";

	public static CultureInfo Culture
	{
		get
		{
			if (!(Language == "tr"))
			{
				return EnglishCulture;
			}
			return TurkishCulture;
		}
	}

	public static event Action? LanguageChanged;

	public static string DetectSystemLanguage()
	{
		if (!string.Equals(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName, "tr", StringComparison.OrdinalIgnoreCase))
		{
			return "en";
		}
		return "tr";
	}

	public static void SetLanguage(string setting)
	{
		string text = ((setting == "tr") ? "tr" : ((setting == "en") ? "en" : DetectSystemLanguage()));
		if (!(text == Language))
		{
			Language = text;
			Loc.LanguageChanged?.Invoke();
		}
	}

	public static string T(string key)
	{
		if (!Strings.TryGetValue(key, out (string, string) value))
		{
			return key;
		}
		if (!(Language == "tr"))
		{
			return value.Item1;
		}
		return value.Item2;
	}

	public static string F(string key, params object[] args)
	{
		return string.Format(CultureInfo.CurrentCulture, T(key), args);
	}

	public static string DaysText(int days, bool recurring)
	{
		days &= 0x7F;
		if (days == 0)
		{
			return T("repeat_once");
		}
		if (recurring && days == 127)
		{
			return T("repeat_daily");
		}
		string text;
		switch (days)
		{
		case 62:
			text = T("repeat_weekdays");
			break;
		case 65:
			text = T("repeat_weekend");
			break;
		default:
		{
			List<string> list = new List<string>();
			int[] array = new int[7] { 1, 2, 3, 4, 5, 6, 0 };
			for (int i = 0; i < array.Length; i++)
			{
				int num = array[i];
				if ((days & (1 << num)) != 0)
				{
					list.Add(T("day_" + num));
				}
			}
			text = string.Join(", ", list);
			break;
		}
		}
		if (!recurring)
		{
			return text;
		}
		return F("repeat_weekly", text);
	}

	private static string Part(int count, string singularKey, string pluralKey)
	{
		return count.ToString(CultureInfo.InvariantCulture) + " " + T((count == 1) ? singularKey : pluralKey);
	}

	public static string Until(DateTime now, DateTime target)
	{
		TimeSpan timeSpan = target - now;
		if (timeSpan <= TimeSpan.FromDays(7.0))
		{
			return ShortSpan(timeSpan);
		}
		DateTime dateTime = now;
		int num = 0;
		int num2 = 0;
		while (dateTime.AddYears(1) <= target)
		{
			dateTime = dateTime.AddYears(1);
			num++;
		}
		while (dateTime.AddMonths(1) <= target)
		{
			dateTime = dateTime.AddMonths(1);
			num2++;
		}
		int num3 = (int)Math.Floor((target - dateTime).TotalDays);
		int num4 = num3 / 7;
		num3 %= 7;
		List<string> list = new List<string>();
		if (num > 0)
		{
			list.Add(Part(num, "unit_year", "unit_years"));
		}
		if (num2 > 0)
		{
			list.Add(Part(num2, "unit_month", "unit_months"));
		}
		if (num4 > 0)
		{
			list.Add(Part(num4, "unit_week", "unit_weeks"));
		}
		if (num3 > 0)
		{
			list.Add(Part(num3, "unit_day", "unit_days"));
		}
		return string.Join(" ", list);
	}

	private static string ShortSpan(TimeSpan span)
	{
		if (span < TimeSpan.Zero)
		{
			span = TimeSpan.Zero;
		}
		int num = (int)Math.Ceiling(span.TotalMinutes);
		if (num <= 0)
		{
			return T("fmt_lt_min");
		}
		List<string> list = new List<string>();
		if (num >= 1440)
		{
			int count = num / 1440;
			int num2 = num % 1440 / 60;
			list.Add(Part(count, "unit_day", "unit_days"));
			if (num2 > 0)
			{
				list.Add(Part(num2, "unit_hour", "unit_hours"));
			}
		}
		else
		{
			int num3 = num / 60;
			int num4 = num % 60;
			if (num3 > 0)
			{
				list.Add(Part(num3, "unit_hour", "unit_hours"));
			}
			if (num4 > 0)
			{
				list.Add(Part(num4, "unit_minute", "unit_minutes"));
			}
		}
		return string.Join(" ", list);
	}

	private static CultureInfo SafeCulture(string name)
	{
		try
		{
			return CultureInfo.GetCultureInfo(name);
		}
		catch (CultureNotFoundException)
		{
			return CultureInfo.InvariantCulture;
		}
	}

	public static string DateText(DateTime date)
	{
		return date.ToString("d MMMM yyyy, dddd", Culture);
	}
}
