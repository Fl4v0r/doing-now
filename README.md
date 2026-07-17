# DoingNow

DoingNow는 Electron으로 만든 작은 데스크톱 상태 표시 위젯입니다.

일반 브라우저 창처럼 보이는 앱이 아니라, 화면 위에 원형 아이콘과 짧은 상태 문구만 떠 있는 형태를 목표로 합니다. 인스타그램의 짧은 상태 표현, 디스코드의 현재 활동 표시, 데스크톱 위젯 느낌을 섞은 개인 프로젝트 첫 버전입니다.

## 주요 기능

- 투명 배경의 작은 원형 상태 위젯
- 기본 창 테두리 없는 `frameless` 창
- 항상 다른 창 위에 표시
- 마우스로 드래그해서 위치 이동
- 원형 이모지 아이콘 표시
- 현재 하는 일 표시
- 한 줄 메모 표시
- 위젯 더블클릭으로 설정 창 열기
- 설정 창에서 아이콘, 현재 하는 일, 메모 수정
- 저장 즉시 위젯에 반영
- 앱을 껐다 켜도 마지막 상태 유지
- 트레이 아이콘 제공
- 트레이 메뉴에서 설정 열기, 위젯 보이기/숨기기, 종료 가능

## 기술 스택

- Electron
- HTML
- CSS
- JavaScript
- JSON 파일 저장

React, TypeScript, 서버, 로그인 기능은 일부러 넣지 않았습니다. Electron의 기본 구조를 공부하기 쉽도록 최대한 단순한 형태로 구성했습니다.

## 실행 방법

프로젝트 폴더로 이동합니다.

```bash
cd /Users/seojinwoo/Documents/doing-now
```

의존성이 없다면 설치합니다.

```bash
npm install
```

앱을 실행합니다.

```bash
npm start
```

실행하면 화면 위에 작은 DoingNow 위젯이 뜹니다. 위젯을 더블클릭하면 설정 창이 열립니다.

## 프로젝트 구조

```txt
doing-now/
├─ assets/
│  └─ .gitkeep
├─ package.json
├─ package-lock.json
├─ main.js
├─ preload.js
├─ index.html
├─ settings.html
├─ style.css
├─ settings.css
├─ renderer.js
├─ settings.js
├─ storage.js
└─ README.md
```

## 파일별 역할

### `package.json`

프로젝트 정보와 실행 스크립트, Electron 의존성을 관리합니다.

`npm start`를 실행하면 Electron이 `main.js`를 시작합니다.

### `main.js`

Electron 앱의 중심입니다.

이 파일은 Electron의 `main process`에서 실행됩니다. 창을 만들고, 트레이 아이콘을 만들고, 설정 창을 열고, IPC 요청을 처리합니다.

주요 개념:

- `BrowserWindow`: HTML/CSS/JS 화면을 담는 데스크톱 창
- `frame: false`: 운영체제 기본 창 테두리 제거
- `transparent: true`: 창 배경 투명화
- `alwaysOnTop: true`: 다른 창보다 위에 표시
- `Tray`: 메뉴바/작업표시줄에 남는 앱 아이콘
- `ipcMain.handle`: renderer process에서 온 요청 처리

### `preload.js`

`main process`와 화면 쪽 JavaScript 사이의 안전한 다리입니다.

이 프로젝트는 `contextIsolation: true`와 `nodeIntegration: false`를 사용합니다. 그래서 화면 쪽 JS가 Node.js나 Electron 기능을 직접 만지지 못합니다.

대신 `preload.js`에서 `window.doingNow`라는 작은 API만 열어줍니다.

### `index.html`

화면 위에 떠 있는 실제 위젯의 HTML입니다.

원형 아이콘, 상태 문구, 한 줄 메모 영역이 들어 있습니다.

### `style.css`

위젯 화면의 디자인입니다.

투명 창 위에서 원형 카드만 떠 보이게 만들고, `-webkit-app-region: drag`로 창을 드래그할 수 있게 합니다.

### `renderer.js`

위젯 화면의 동작을 담당합니다.

저장된 상태를 불러와 화면에 표시하고, 위젯을 더블클릭하면 설정 창을 열도록 `main.js`에 요청합니다.

### `settings.html`

설정 창의 HTML입니다.

아이콘, 현재 하는 일, 한 줄 메모를 입력하는 폼이 들어 있습니다.

### `settings.css`

설정 창의 디자인입니다.

입력창, 미리보기, 저장 버튼 스타일을 담당합니다.

### `settings.js`

설정 창의 동작을 담당합니다.

입력값을 읽고, 미리보기를 갱신하고, 저장 버튼을 누르면 `main.js`에 저장을 요청합니다.

### `storage.js`

상태 데이터를 JSON 파일로 저장하고 불러오는 모듈입니다.

앱을 껐다 켜도 마지막 상태가 유지되는 이유가 이 파일에 있습니다.

저장 위치는 Electron의 `app.getPath("userData")`를 사용합니다.

macOS에서는 보통 다음과 비슷한 위치에 저장됩니다.

```txt
~/Library/Application Support/doing-now/doing-now-state.json
```

### `assets/`

나중에 앱 아이콘, 트레이 이미지, 프로필 이미지 같은 정적 파일을 넣기 위한 폴더입니다.

현재는 빈 폴더를 Git에서 유지하기 위해 `.gitkeep`만 들어 있습니다.

## Electron 핵심 흐름

이 앱은 크게 세 부분으로 나뉩니다.

```txt
main.js
  └─ Electron 앱 전체 관리

preload.js
  └─ 안전한 API 연결

renderer.js / settings.js
  └─ 화면에서 DOM 조작
```

설정 저장 흐름은 다음과 같습니다.

```txt
settings.js
  입력값 읽기
  ↓
preload.js
  window.doingNow.saveState()
  ↓
main.js
  ipcMain.handle("state:save")
  ↓
storage.js
  JSON 파일 저장
  ↓
main.js
  열린 창에 state:updated 이벤트 전송
  ↓
renderer.js
  위젯 화면 즉시 갱신
```

## 공부 추천 순서

처음부터 전부 이해하려고 하기보다 아래 순서대로 보는 것을 추천합니다.

1. `package.json`
2. `main.js`
3. `preload.js`
4. `index.html`
5. `renderer.js`
6. `settings.html`
7. `settings.js`
8. `storage.js`
9. `style.css`
10. `settings.css`

가장 중요한 파일은 `main.js`, `preload.js`, `renderer.js`, `settings.js`, `storage.js`입니다.

HTML/CSS는 화면 모양을 만들고, JavaScript 파일들은 앱이 실제로 움직이는 방식을 담당합니다.

## 직접 수정해보기 좋은 부분

처음 공부할 때는 아래처럼 작은 수정부터 해보면 좋습니다.

- 기본 이모지 바꾸기
- 기본 상태 문구 바꾸기
- 위젯 크기 바꾸기
- 원형 카드 색상 바꾸기
- 메모가 비어 있을 때 표시되는 기본 문구 바꾸기
- 트레이 메뉴 항목 추가하기
- 설정 창 크기 조절하기

## 나중에 추가하면 좋은 기능

- 상태 프리셋 저장
- 아이콘 이미지 업로드
- 상태 변경 기록
- 오늘 한 일 목록
- 단축키로 설정 창 열기
- 위젯 위치 저장
- 앱 패키징

## 패키징 안내

현재 프로젝트는 개발 실행용입니다.

나중에 `.dmg`, `.exe` 같은 설치 파일로 만들고 싶다면 `electron-builder`를 추가할 수 있습니다.

```bash
npm install --save-dev electron-builder
```

패키징은 앱 아이콘, 앱 이름, 빌드 설정이 필요하므로 프로젝트가 조금 더 안정된 뒤 추가하는 것을 추천합니다.

