# Hatirlatici

A lightweight reminder & alarm app for Windows 10/11, built with .NET 8 + WPF.

## Features

- One-time or repeating reminders (selected weekdays or every day) and date reminders
- Native Windows toast notifications, with a tray fallback
- Runs in the background; tray icon; optional start with Windows
- Light / dark / system theme, Windows 10 & Windows 11 styles, English and Turkish
- Single instance; reminders stored locally in `%APPDATA%\Alarmia\alarms.json` (with backup)
- Self-installing: per-user install, shortcuts, uninstall entry

## Download

Grab **`Hatirlatici.exe`** from the [Releases](https://github.com/mudoss/Hatirlatici/releases) page — self-contained, no .NET install needed.

- **Install**: run `Hatirlatici.exe --install`
- **Uninstall**: run `Hatirlatici.exe --uninstall`
- **Background**: `--background` starts minimized to the tray

## Build

```powershell
cd src
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ..\dist
```

The repository is a reconstructed source of the original v1.0.0 binary (internal assembly name `Alarmia`); behaviour is identical.

## License

[MIT](LICENSE)
