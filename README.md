# Hatirlatici

A lightweight, modern reminder & alarm app for Windows 10/11, built with **.NET 8 + WPF**.

The app runs quietly in the background, wakes you with a toast notification when a reminder is due, and keeps a clean card-based list of all your reminders.

![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11-0078D4)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![License](https://img.shields.io/badge/license-MIT-green)

## Features

- **One-time or repeating reminders** — pick a time, optionally repeat on selected weekdays or every day.
- **Date reminders** — schedule a reminder for a specific day with a built-in month picker.
- **Toast notifications** — native Windows notifications (with a system-tray fallback if toasts are unavailable).
- **Runs in the background** — closing the window hides it; reminders keep firing.
- **System tray icon** — optional tray icon with Open / Exit menu.
- **Start with Windows** — optional auto-start (per-user, no admin rights required).
- **Light / Dark / System theme** — follows the Windows accent colour automatically.
- **Windows 11 & Windows 10 styles** — switchable window chrome.
- **English & Turkish** — automatic language detection (`auto`), or choose manually.
- **Single instance** — launching the app again brings the existing window to the front.
- **Safe storage** — reminders live in `%APPDATA%\Alarmia\alarms.json` with an automatic `.bak` backup and recovery if the file gets corrupted.
- **Self-installing** — the EXE installs itself to `%LOCALAPPDATA%\Programs\Hatirlatici`, creates Desktop/Start Menu shortcuts and registers an uninstall entry (per-user, no UAC prompt needed).

## Download

Grab the latest **`Hatirlatici.exe`** from the [Releases](https://github.com/mudoss/Hatirlatici/releases) page.

- **Portable / self-contained**: double-click to run. No .NET runtime installation needed.
- **Install**: run `Hatirlatici.exe --install` (or rename it so the name contains `setup`, e.g. `Hatirlatici-Setup.exe`, and run it).
- **Uninstall**: Settings → Windows "Apps & features" → *Hatirlatici* (registered under its Turkish display name), or run `Hatirlatici.exe --uninstall`.

### Command-line switches

| Switch | Effect |
| --- | --- |
| `--install` | Install for the current user, create shortcuts, register uninstall entry |
| `--uninstall` | Remove the app (and optionally your reminder data) |
| `--background` | Start minimized to the tray without showing the main window |

> Requires **Windows 10 version 2004 (build 19041)** or newer, x64.

## Build from source

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) on Windows.

```powershell
cd src
dotnet build -c Release
```

The output is in `src\bin\Release\net8.0-windows10.0.19041.0\`.

To produce a single-file, self-contained executable like the release:

```powershell
cd src
dotnet publish -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:EnableCompressionInSingleFile=true -p:DebugType=none
```

### CI

Every push to `main` builds the project and publishes a single-file `Hatirlatici.exe` as a build artifact under **Actions** (no release is created automatically).

## Project layout

```
src/
  Hatirlatici.csproj      Project file (net8.0-windows, WPF + Windows Forms for the tray icon)
  App.xaml / App.xaml.cs  Application startup, single instance, tray, theme, background loop
  MainWindow.xaml(.cs)    Main window: reminder list, editor overlay, settings overlay
  Controls/
    NumberSpinner.xaml(.cs)  Hour / minute spinner with animated digits
    MonthPicker.cs           Month calendar picker for date reminders
  Core/                   Models and storage (no UI dependencies)
    Alarm.cs               Reminder model (time, weekdays, one-time date, name, enabled)
    AlarmScheduler.cs      Next-occurrence calculation and missed-reminder detection
    AlarmStore.cs          JSON persistence with backup / corruption recovery
    AppPaths.cs            %APPDATA%\Alarmia data folder helpers
    AppSettings.cs         User settings model + sanitisation
    SettingsStore.cs       Settings JSON persistence
    RepeatMode.cs          Repeat flags helpers
    FiredAlarm.cs          Event payload when a reminder fires
    Loc.cs                 English / Turkish localisation and relative-time formatting
    Log.cs                 Simple rotating log file (alarmia.log)
    SafeJson.cs            Defensive JSON reading
    ProcessResult.cs       Helper result type
  Services/               Windows integration
    AlarmEngine.cs         Background timer that fires due reminders
    ToastService.cs        Windows toast notifications (WinRT)
    TrayService.cs         System tray icon and context menu
    SingleInstance.cs      Named mutex + event to focus the running instance
    StartupService.cs      "Start with Windows" registry entry
    Installer.cs           Per-user install / uninstall and shortcuts
    ShellShortcut.cs       .lnk shortcut creation (IShellLink)
    ThemeService.cs        Light / dark palette and Win10 / Win11 styling
    SystemAccent.cs        Watches the Windows accent colour
  ViewModels/
    AlarmItemViewModel.cs  Item view model shown in the reminder list
  Themes/Styles.xaml      Colours, brushes and control styles
  Assets/                 App icon (.ico) and notification icon (.png)
  app.manifest            Per-monitor DPI awareness, Windows 10/11 compatibility
  app.ico                 Application icon
.github/workflows/build.yml   CI: builds the project and publishes a single-file EXE
```

## Data & privacy

Everything is stored locally — the app makes **no network requests** and collects no telemetry.

| Path | Contents |
| --- | --- |
| `%APPDATA%\Alarmia\alarms.json` | Your reminders (`alarms.json.bak` backup lives next to it) |
| `%APPDATA%\Alarmia\settings.json` | Theme, language, window style, tray and startup preferences |
| `%APPDATA%\Alarmia\alarmia.log` | Diagnostic log |
| `%APPDATA%\Alarmia\icon.png` | Icon used by toast notifications |

## Notes about the source

This repository is a **decompiled and reconstructed source** of the original `Hatirlatici.exe` (v1.0.0), produced with ILSpy and the BAML decompiler, then cleaned up so it compiles as a normal WPF project:

- The internal assembly/namespace name is `Alarmia`; the product name is **Hatirlatici** (its Windows display name is localised).
- Compiler-generated `InitializeComponent` / `IComponentConnector` plumbing was removed and replaced by real XAML files (`App.xaml`, `MainWindow.xaml`, `Controls/NumberSpinner.xaml`, `Themes/Styles.xaml`).
- Behaviour is identical to the original binary; the original EXE is attached to the Releases page for comparison.

## License

[MIT](LICENSE)
