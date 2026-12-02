# DoingNow

한국어 | [English](README.en.md)

![플랫폼 Windows](https://img.shields.io/badge/platform-Windows-0078D4)
![.NET 10 및 WinForms](https://img.shields.io/badge/.NET_10-WinForms-512BD4)

DoingNow는 현재 사용 중인 프로그램을 보여주고 짧은 상태 메시지를 남길 수 있는 Windows 데스크톱 앱입니다. 컴퓨터공학 수업 프로젝트로 시작했으며 이후에도 개인 프로젝트로 개발할 예정입니다. 현재 앱은 오프라인에서 동작합니다. 서버 연동과 기기 간 실시간 통신은 추후 개발 예정입니다.

## 주요 기능과 개발 현황

**현재 소스는 위젯 중심 UI를 사용합니다.** DoingNow는 기본 340px 너비의 위젯으로 시작하며, 저장된 위치가 없으면 주 화면 오른쪽 아래에 표시됩니다.

- 2.5초마다 활성 프로그램을 감지하고 활동 지속 시간을 표시합니다. 5분 동안 입력이 없으면 자리 비움으로 표시합니다.
- 자동 감지, 수동 입력, 활동 표시 끄기 중 하나를 선택합니다. 자동 감지는 DoingNow 자체를 제외합니다.
- 위젯에서 최대 60자의 한마디를 수정합니다. 입력을 비운 뒤 보내기 버튼을 누르면 한마디가 삭제됩니다. 저장한 한마디는 재실행 후에도 표시됩니다.
- 상단 제목을 드래그해 위젯을 옮기고 핀 아이콘으로 항상 위에 표시를 전환합니다. 위치와 핀 설정은 재실행 후 복원됩니다. 하단 활동 아이콘에서 자동 감지, 수동 입력, 활동 표시 끄기를 선택합니다.
- 그룹 선택 목록에서 로컬 그룹을 전환합니다. 하단 **그룹 관리** 아이콘으로 그룹을 만들거나 이름을 바꾸고 삭제하며, 테스트 구성원의 이름·활동·한마디를 수정합니다. 위젯의 본인 행은 실제 활동 상태를 표시하고 예시 구성원에는 **테스트**를 표시합니다.
- 하단 **활동 기록** 아이콘으로 날짜별 프로그램 사용 시작·종료 시각과 지속 시간을 확인하고 해당 날짜의 기록을 삭제합니다. 자동 감지에서 확인한 프로그램을 기록하며 자리 비움과 표시 끄기 시간은 제외합니다.
- 하단 **활동 통계** 아이콘으로 날짜별 또는 전체 기간의 프로그램별 누적 시간을 그래프로 확인합니다. **오늘**을 누르면 오늘의 총 활동 시간과 가장 많이 사용한 프로그램을 확인할 수 있습니다.
- 첫 실행에 닉네임을 설정합니다. 상단 **설정** 아이콘으로 닉네임, 활동 표시 방식, 핀 상태와 위젯 위치를 관리하고 로컬 데이터를 초기화합니다.
- 상단 **최소화**는 작업 표시줄로, **닫기**와 Alt+F4는 Windows 알림 영역으로 보냅니다. 트레이 아이콘을 두 번 클릭하거나 **위젯 열기**를 선택해 복원합니다. **완전 종료**는 활동 기록을 저장하고 앱을 종료합니다.

활동 감지에는 프로세스 이름과 입력 유휴 시간을 사용합니다. 창 제목, 문서 내용, URL, 키 입력 내용은 수집 범위에서 제외합니다. 닉네임과 활동 표시 방식, 한마디, 오버레이 설정, 그룹 및 선택 정보, 사용 기록은 `%LOCALAPPDATA%/DoingNow/`에 각각 `app-settings.json`, `message.json`, `overlay.json`, `groups.json`, `activity-history.json`으로 저장됩니다.

## 실행 화면

Windows에서 앱을 실행하고 검증한 후 실제 스크린샷을 [docs/screenshots](docs/screenshots)에 추가합니다.

## 다운로드 및 실행

1. [GitHub Releases](https://github.com/Fl4v0r/doing-now/releases)에서 `v0.1.0`이 공개되면 **Assets**의 `DoingNow-v0.1.0-win-x64.zip`을 다운로드합니다.
2. Windows 11 x64에서 ZIP을 압축 해제하고 `DoingNow.exe`를 실행합니다.
3. 처음 실행할 때 닉네임을 설정합니다. 앱을 종료하려면 Windows 알림 영역의 DoingNow 메뉴에서 **완전 종료**를 선택합니다.

배포 파일에는 .NET Desktop Runtime과 v0.1.0 당시의 UI가 포함됩니다. 위젯 중심 UI는 현재 소스를 빌드해 확인할 수 있습니다. v0.1.0 ZIP과 실행 파일은 macOS에서 교차 빌드하고 확인했으며, 실제 Windows 실행 검증은 남아 있습니다.

## 시스템 요구사항 및 설치

C#, .NET 10, Windows Forms, Win32 API, 로컬 JSON을 사용합니다. 소스에서 빌드하려면 Windows 11, .NET 10 SDK, **.NET 데스크톱 개발** 워크로드를 설치한 Visual Studio 2026이 필요합니다.

1. 저장소를 복제하고 `DoingNow.sln`을 엽니다.
2. `DoingNow`를 시작 프로젝트로 지정합니다.
3. 디버깅 실행은 `F5`, 디버깅 없이 실행하려면 `Ctrl+F5`를 누릅니다.

Windows 터미널에서 저장소 루트로 이동해 다음 명령을 실행할 수도 있습니다.

```shell
dotnet build DoingNow.sln
dotnet run --project DoingNow/DoingNow.csproj
```

런타임이 포함되지 않은 빌드를 다른 Windows PC에서 실행하려면 .NET 10 Desktop Runtime이 필요합니다. Apple Silicon macOS에서 솔루션과 Windows x64 프로젝트를 교차 빌드했습니다. 실제 Win32 감지, 오버레이 포커스와 다중 모니터 동작, 그룹·기록·통계 화면, 닉네임과 설정 복원, 시스템 트레이 및 Visual Studio 디자이너는 Windows에서 확인해야 합니다. 자세한 검증 내역은 [PROGRESS.md](PROGRESS.md)에 있습니다.

## 프로젝트 구조

| 경로 | 역할 |
| --- | --- |
| `DoingNow.sln` | Visual Studio 솔루션 |
| `DoingNow/Forms/` | 위젯, 상세 기능 창과 커스텀 대화 상자 |
| `DoingNow/Controls/` | 공통 테마 컨트롤, 구성원 목록, 그룹·기록·통계·설정 화면 |
| `DoingNow/Models/` | 활동 표시 모드, 앱과 오버레이 설정, 그룹과 구성원, 활동 기록 모델 |
| `DoingNow/Services/` | 활동 감지, 상태와 그룹 관리, 기록 및 통계 집계, 로컬 저장과 초기화 |
| `DoingNow/Utilities/` | 디자인 토큰, 공통 표시 문구와 창 위치 계산 |
| `docs/screenshots/` | 검증된 Windows 스크린샷 위치 |
| `PROGRESS.md` | 단계별 개발 및 검증 기록 |

## 로드맵

| Phase | 범위 | 상태 |
| --- | --- | --- |
| 1–2 | WinForms 대시보드, 활동 감지, 수동 상태, 한마디 | 구현 완료 |
| 3 | 데스크톱 오버레이 및 활동 상태 공유 | 구현 완료 |
| 4 | 로컬 그룹 및 테스트 구성원 데이터 | 구현 완료 |
| 5 | 활동 기록, 통계 및 로컬 저장 | 구현 완료 |
| 6 | 설정, 시스템 트레이 및 UI 개선 | 구현 완료 |
| 7 | Windows 실행 검증 및 기말평가 제출 | 예정 |

기존 Electron 구현은 [`legacy` 브랜치](https://github.com/Fl4v0r/doing-now/tree/legacy)에 보존합니다. `main` 브랜치에서는 Windows Forms 구현을 개발합니다.

## 참고 자료 및 의존성

- [Windows Forms 개요](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/overview/) 및 [Visual Studio와 .NET 호환성](https://learn.microsoft.com/en-us/dotnet/core/install/windows)
- Win32 문서의 [활성 창](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getforegroundwindow), [창의 프로세스 ID](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getwindowthreadprocessid), [입력 유휴 시간](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getlastinputinfo)
- WinForms의 [활성화 없이 창 표시](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.showwithoutactivation)
- 참조하는 [.NET 런타임](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT)과 [Windows Forms](https://github.com/dotnet/winforms/blob/main/LICENSE.TXT)의 라이선스는 MIT입니다. 외부 NuGet 패키지나 외부에서 복사한 소스 코드는 사용하지 않았습니다.
