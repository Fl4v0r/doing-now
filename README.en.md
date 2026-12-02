# DoingNow

[한국어](README.md) | English

![Platform Windows](https://img.shields.io/badge/platform-Windows-0078D4)
![.NET 10 and WinForms](https://img.shields.io/badge/.NET_10-WinForms-512BD4)

DoingNow is a Windows desktop app that shows which program you are using and lets you leave a short status message. It began as a computer science course project and is intended to continue as a personal project. The current app works offline. Server integration and real-time communication between devices are planned for future development.

## Features and status

**The current source uses a widget-first UI.** DoingNow opens as a 340px-wide widget at the bottom-right of the primary screen when it has no saved position.

- Detect the active program every 2.5 seconds, see how long it has been active, and show an away status after five minutes without input.
- Choose automatic detection, enter an activity manually, or hide the activity. Automatic detection skips DoingNow itself.
- Edit a status message of up to 60 characters in the widget. Clear the input and press Send to delete it. Saved messages are restored on restart.
- Drag the title to move the widget and use the pin icon to toggle always-on-top. Position and pin state are restored on restart. Use the activity icon in the footer to select automatic, manual, or hidden activity.
- Switch groups with the local group picker. Open **Groups** in the footer to create, rename, or delete local groups and edit test members' names, activities, and messages. Your own row shows your current activity status. Example members are marked **Test**.
- Open **Activity History** in the footer to see program start and end times and durations for a selected date, or delete that day's records. History records programs identified by automatic detection and excludes time away or with activity hidden.
- Open **Statistics** in the footer for a chart of cumulative time per program for a day or for all time. Choose **Today** to see today's total activity time and most-used program.
- Choose a nickname on first launch. Open **Settings** from the header to manage your nickname, activity mode, pin state, widget position, and local data reset.
- **Minimize** sends the widget to the taskbar. **Close** and Alt+F4 send it to the Windows notification area. Double-click the tray icon or choose **Open widget** to restore it. Choose **Exit** to save activity history and quit.

Detection uses process names and input idle time. Window titles, document contents, URLs, and keystrokes are outside the data collected. The nickname and activity mode, message, overlay settings, groups with their selection, and activity records are stored in `%LOCALAPPDATA%/DoingNow/` as `app-settings.json`, `message.json`, `overlay.json`, `groups.json`, and `activity-history.json`, respectively.

## Screenshots

Windows screenshots will be added to [docs/screenshots](docs/screenshots) after the app has been run and verified on Windows.

## Download and run

1. Once `v0.1.0` is published on [GitHub Releases](https://github.com/Fl4v0r/doing-now/releases), download `DoingNow-v0.1.0-win-x64.zip` from **Assets**.
2. Extract the ZIP on Windows 11 x64 and run `DoingNow.exe`.
3. Set a nickname on first launch. To quit, choose **Exit** from the DoingNow menu in the Windows notification area.

The distribution includes the .NET Desktop Runtime and the v0.1.0 interface. Build the current source to try the widget-first UI. The v0.1.0 ZIP and executable were cross-built and checked on macOS. Windows runtime verification is still pending.

## Requirements and setup

The project uses C#, .NET 10, Windows Forms, Win32 APIs, and local JSON. To build from source, use Windows 11, the .NET 10 SDK, and Visual Studio 2026 with the **.NET desktop development** workload.

1. Clone this repository and open `DoingNow.sln`.
2. Set `DoingNow` as the startup project.
3. Press `F5` to run with debugging or `Ctrl+F5` to run without debugging.

From a Windows terminal at the repository root:

```shell
dotnet build DoingNow.sln
dotnet run --project DoingNow/DoingNow.csproj
```

Running a framework-dependent build on another Windows PC requires the .NET 10 Desktop Runtime. The solution and Windows x64 project have been cross-built on Apple Silicon macOS. Actual Win32 detection, overlay focus and multi-monitor behavior, group, history and statistics screens, nickname and settings restoration, the system tray, and the Visual Studio designer still need verification on Windows. See [PROGRESS.md](PROGRESS.md) for verification details.

## Project layout

| Path | Purpose |
| --- | --- |
| `DoingNow.sln` | Visual Studio solution |
| `DoingNow/Forms/` | Widget, details window, and custom dialogs |
| `DoingNow/Controls/` | Themed controls, member list, groups, history, statistics, and settings views |
| `DoingNow/Models/` | Activity mode, app and overlay settings, group, member, and activity record models |
| `DoingNow/Services/` | Activity detection, state and group management, history and statistics, and local storage and reset |
| `DoingNow/Utilities/` | Design tokens, shared display text, and window placement |
| `docs/screenshots/` | Location for verified Windows screenshots |
| `PROGRESS.md` | Phase and verification log |

## Roadmap

| Phase | Scope | Status |
| --- | --- | --- |
| 1–2 | WinForms dashboard, activity detection, manual activity, and status messages | Implemented |
| 3 | Desktop overlay and shared activity state | Implemented |
| 4 | Local groups and simulated member data | Implemented |
| 5 | Activity history, statistics, and local storage | Implemented |
| 6 | Settings, system tray, and UI polish | Implemented |
| 7 | Windows verification and course submission | Planned |

The original Electron implementation is preserved on the [`legacy` branch](https://github.com/Fl4v0r/doing-now/tree/legacy). The `main` branch is the Windows Forms implementation.

## References and dependencies

- [Windows Forms overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/overview/) and [Visual Studio and .NET compatibility](https://learn.microsoft.com/en-us/dotnet/core/install/windows)
- Win32 documentation for [foreground windows](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getforegroundwindow), [window process IDs](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getwindowthreadprocessid), and [idle input](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getlastinputinfo)
- WinForms documentation for [showing a form without activation](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.showwithoutactivation)
- The referenced [.NET runtime](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT) and [Windows Forms](https://github.com/dotnet/winforms/blob/main/LICENSE.TXT) projects use the MIT license. This implementation has no third-party NuGet packages or copied external source code.
