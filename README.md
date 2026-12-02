# DoingNow

English | [한국어](README.ko.md)

![Platform Windows](https://img.shields.io/badge/platform-Windows-0078D4)
![.NET 10 and WinForms](https://img.shields.io/badge/.NET_10-WinForms-512BD4)

DoingNow is a Windows desktop app that shows which program you are using and lets you leave a short status message. It began as a computer science course project and is intended to continue as a personal project. The current app works offline. Server integration and real-time communication between devices are planned for future development.

## Features and status

**Phase 2 is implemented.** Use the dashboard to:

- Detect the active program every 2.5 seconds, see how long it has been active, and show an away status after five minutes without input.
- Choose automatic detection, enter an activity manually, or hide the activity. Automatic detection skips DoingNow itself.
- Write, edit, or delete a status message of up to 60 characters. Saved messages are restored on restart.

Detection uses process names and input idle time. Window titles, document contents, URLs, and keystrokes are outside the data collected. Messages are stored in `%LOCALAPPDATA%/DoingNow/message.json`.

## Screenshots

Windows screenshots will be added to [docs/screenshots](docs/screenshots) after the app has been run and verified on Windows.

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

Running a framework-dependent build on another Windows PC requires the .NET 10 Desktop Runtime. The solution and Windows x64 project have been cross-built on Apple Silicon macOS. Actual Win32 detection, screen scaling, and the Visual Studio designer still need verification on Windows. See [PROGRESS.md](PROGRESS.md) for verification details.

## Project layout

| Path | Purpose |
| --- | --- |
| `DoingNow.sln` | Visual Studio solution |
| `DoingNow/Forms/` | Main window and navigation |
| `DoingNow/Controls/` | Dashboard controls |
| `DoingNow/Models/` | Activity mode model |
| `DoingNow/Services/` | Activity detection, state, and local message storage |
| `docs/screenshots/` | Location for verified Windows screenshots |
| `PROGRESS.md` | Phase and verification log |

## Roadmap

| Phase | Scope | Status |
| --- | --- | --- |
| 1–2 | WinForms dashboard, activity detection, manual activity, and status messages | Implemented |
| 3 | Desktop overlay and shared activity state | Planned |
| 4 | Local groups and simulated member data | Planned |
| 5 | Activity history, statistics, and local storage | Planned |
| 6 | Settings, system tray, and UI polish | Planned |
| 7 | Windows verification and course submission | Planned |

The original Electron implementation is preserved on the [`legacy` branch](https://github.com/Fl4v0r/doing-now/tree/legacy). The `main` branch is the Windows Forms implementation.

## References and dependencies

- [Windows Forms overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/overview/) and [Visual Studio and .NET compatibility](https://learn.microsoft.com/en-us/dotnet/core/install/windows)
- Win32 documentation for [foreground windows](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getforegroundwindow), [window process IDs](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getwindowthreadprocessid), and [idle input](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getlastinputinfo)
- The referenced [.NET runtime](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT) and [Windows Forms](https://github.com/dotnet/winforms/blob/main/LICENSE.TXT) projects use the MIT license. This implementation has no third-party NuGet packages or copied external source code.
