const path = require("path");
const { app, BrowserWindow, Tray, Menu, ipcMain, nativeImage } = require("electron");
const { loadState, saveState } = require("./storage");

// main.js는 Electron의 main process에서 실행됩니다.
// main process는 브라우저 화면 안의 JS가 아니라, 앱 전체를 관리하는 Node.js 쪽 코드입니다.
// 창 만들기, 트레이 메뉴 만들기, 파일 저장처럼 운영체제와 가까운 일은 여기서 처리합니다.

// BrowserWindow 객체를 변수에 보관해야 나중에 show/hide/focus 같은 조작을 할 수 있습니다.
// 변수에 안 담아두면 JavaScript 가비지 컬렉션 때문에 창이 의도치 않게 사라질 수 있습니다.
let widgetWindow;
let settingsWindow;
let tray;
let currentState;

// macOS 전용 처리를 위해 현재 운영체제가 macOS인지 확인합니다.
const isMac = process.platform === "darwin";

function createTrayIcon() {
  // 별도 이미지 파일 없이도 동작하도록 작은 SVG를 Tray 아이콘으로 만듭니다.
  // 실제 앱으로 키울 때는 assets/tray.png 같은 파일로 교체하면 됩니다.
  const svg = `
    <svg xmlns="http://www.w3.org/2000/svg" width="32" height="32" viewBox="0 0 32 32">
      <rect width="32" height="32" rx="16" fill="#18181b"/>
      <circle cx="16" cy="16" r="10" fill="#7dd3fc"/>
      <circle cx="20" cy="12" r="4" fill="#f9a8d4"/>
    </svg>
  `;

  return nativeImage.createFromDataURL(`data:image/svg+xml;charset=utf-8,${encodeURIComponent(svg)}`);
}

function broadcastState() {
  // 설정이 저장되면 열린 창들에게 새 상태를 알려줍니다.
  // webContents.send는 main process에서 renderer process로 이벤트를 보내는 IPC 방식입니다.
  if (widgetWindow && !widgetWindow.isDestroyed()) {
    widgetWindow.webContents.send("state:updated", currentState);
  }

  if (settingsWindow && !settingsWindow.isDestroyed()) {
    settingsWindow.webContents.send("state:updated", currentState);
  }
}

function createWidgetWindow() {
  // BrowserWindow는 Electron에서 HTML/CSS/JS 화면을 담는 데스크톱 창입니다.
  widgetWindow = new BrowserWindow({
    // 투명 위젯이므로 일반 앱 창보다 작게 잡습니다.
    width: 260,
    height: 270,
    frame: false, // 운영체제 기본 창 테두리와 타이틀바를 제거합니다.
    transparent: true, // HTML 바깥 영역을 진짜 투명하게 만듭니다.
    alwaysOnTop: true, // 다른 창보다 위에 떠 있게 만듭니다.
    resizable: false,
    maximizable: false,
    fullscreenable: false,
    skipTaskbar: true,
    hasShadow: false,
    // HTML/CSS가 로드되기 전에 빈 창이 깜빡이지 않도록 처음에는 숨겨둡니다.
    show: false,
    webPreferences: {
      // preload는 renderer가 사용할 안전한 API를 미리 주입하는 파일입니다.
      preload: path.join(__dirname, "preload.js"),
      contextIsolation: true, // preload에서 공개한 API만 웹 페이지가 사용하게 합니다.
      // renderer에서 require("fs") 같은 Node.js 기능을 직접 쓰지 못하게 막습니다.
      nodeIntegration: false
    }
  });

  // index.html이 실제 위젯 화면입니다.
  widgetWindow.loadFile("index.html");

  // ready-to-show는 창 내용이 그릴 준비가 된 시점입니다.
  widgetWindow.once("ready-to-show", () => {
    widgetWindow.show();
  });

  // macOS에서 전체 화면 앱 위에도 떠 있게 하는 보조 설정입니다.
  widgetWindow.setAlwaysOnTop(true, "floating");
  widgetWindow.setVisibleOnAllWorkspaces(true, { visibleOnFullScreen: true });

  widgetWindow.on("closed", () => {
    // 닫힌 창 객체를 계속 들고 있지 않도록 비워줍니다.
    widgetWindow = null;
  });
}

function createSettingsWindow() {
  // 설정 창이 이미 열려 있으면 새로 만들지 않고 앞으로 가져옵니다.
  if (settingsWindow && !settingsWindow.isDestroyed()) {
    settingsWindow.focus();
    return settingsWindow;
  }

  settingsWindow = new BrowserWindow({
    width: 420,
    height: 430,
    title: "DoingNow 설정",
    resizable: false,
    minimizable: false,
    maximizable: false,
    // parent를 지정하면 설정 창이 위젯 앱과 연결된 보조 창처럼 동작합니다.
    parent: widgetWindow || undefined,
    webPreferences: {
      preload: path.join(__dirname, "preload.js"),
      contextIsolation: true,
      nodeIntegration: false
    }
  });

  // settings.html이 설정 폼 화면입니다.
  settingsWindow.loadFile("settings.html");

  settingsWindow.on("closed", () => {
    settingsWindow = null;
  });

  return settingsWindow;
}

function updateTrayMenu() {
  if (!tray) return;

  // 현재 위젯이 보이는지에 따라 메뉴 문구를 바꿉니다.
  const isWidgetVisible = Boolean(widgetWindow && widgetWindow.isVisible());

  // Tray는 메뉴바/작업표시줄 쪽에 남는 작은 앱 아이콘입니다.
  tray.setContextMenu(Menu.buildFromTemplate([
    {
      label: "설정 열기",
      click: () => createSettingsWindow()
    },
    {
      label: isWidgetVisible ? "위젯 숨기기" : "위젯 보이기",
      click: () => {
        // 위젯 창이 아예 없다면 새로 만들고, 있다면 보이기/숨기기를 토글합니다.
        if (!widgetWindow) {
          createWidgetWindow();
          return;
        }

        if (widgetWindow.isVisible()) {
          widgetWindow.hide();
        } else {
          widgetWindow.show();
        }

        updateTrayMenu();
      }
    },
    { type: "separator" },
    {
      label: "종료",
      click: () => {
        app.isQuitting = true;
        app.quit();
      }
    }
  ]));
}

function createTray() {
  // Tray는 앱이 창을 숨겨도 메뉴바/상태 영역에 남아 있게 해주는 아이콘입니다.
  tray = new Tray(createTrayIcon());
  tray.setToolTip("DoingNow");

  // 트레이 아이콘을 클릭하면 위젯을 빠르게 보이거나 숨깁니다.
  tray.on("click", () => {
    if (widgetWindow && widgetWindow.isVisible()) {
      widgetWindow.hide();
    } else if (widgetWindow) {
      widgetWindow.show();
    } else {
      createWidgetWindow();
    }

    updateTrayMenu();
  });
  updateTrayMenu();
}

app.whenReady().then(() => {
  // Electron 앱 준비가 끝난 뒤 저장된 상태를 읽고 창을 만듭니다.
  // app.whenReady() 이전에는 BrowserWindow 같은 일부 Electron API를 쓰면 문제가 날 수 있습니다.
  currentState = loadState(app);

  createWidgetWindow();
  createTray();

  if (isMac) {
    // 이 앱은 작게 떠 있는 위젯 컨셉이라 macOS Dock 아이콘은 숨깁니다.
    app.dock.hide();
  }

  app.on("activate", () => {
    // macOS에서는 Dock 아이콘 클릭 등으로 앱이 다시 활성화될 수 있습니다.
    if (!widgetWindow) {
      createWidgetWindow();
    }
  });
});

app.on("window-all-closed", (event) => {
  // 트레이 앱처럼 동작하게 전체 창이 닫혀도 앱은 유지합니다.
  // 사용자는 트레이 메뉴의 종료를 눌러 완전히 종료할 수 있습니다.
  event.preventDefault();
});

// ipcMain.handle은 renderer가 ipcRenderer.invoke로 요청할 수 있는 API를 만듭니다.
// "state:get"은 현재 상태를 읽는 요청입니다.
ipcMain.handle("state:get", () => currentState);

// "state:save"는 설정 창에서 저장 버튼을 눌렀을 때 호출됩니다.
ipcMain.handle("state:save", (_event, nextState) => {
  currentState = saveState(app, nextState);
  broadcastState();
  return currentState;
});

// 위젯 renderer가 직접 BrowserWindow를 만들 수 없으므로 main process에 요청합니다.
ipcMain.handle("settings:open", () => {
  createSettingsWindow();
});

// 트레이 메뉴나 preload API에서 위젯 숨기기를 요청할 때 사용합니다.
ipcMain.handle("widget:hide", () => {
  if (widgetWindow && !widgetWindow.isDestroyed()) {
    widgetWindow.hide();
    updateTrayMenu();
  }
});

// 앱을 완전히 종료하는 요청입니다. 일반 창 닫기와 달리 app.quit()을 호출합니다.
ipcMain.handle("app:quit", () => {
  app.isQuitting = true;
  app.quit();
});
