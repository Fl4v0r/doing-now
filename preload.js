const { contextBridge, ipcRenderer } = require("electron");

// preload.js는 main process와 renderer process 사이의 안전한 다리입니다.
// contextIsolation: true 상태에서는 웹 페이지가 Node.js/Electron 전체 권한을 직접 만질 수 없습니다.
// 대신 필요한 기능만 window.doingNow로 작게 공개해 보안 위험을 줄입니다.
contextBridge.exposeInMainWorld("doingNow", {
  // invoke는 main.js의 ipcMain.handle("state:get", ...)과 짝을 이룹니다.
  // renderer는 이 함수를 호출해서 저장된 현재 상태를 받아옵니다.
  getState: () => ipcRenderer.invoke("state:get"),

  // 설정 창에서 새 값을 저장할 때 사용합니다.
  saveState: (state) => ipcRenderer.invoke("state:save", state),

  // 위젯을 더블클릭했을 때 설정 창을 열도록 main process에 부탁합니다.
  openSettings: () => ipcRenderer.invoke("settings:open"),

  // 지금은 트레이 메뉴가 주로 사용하지만, renderer에서도 숨기기/종료 API를 쓸 수 있게 열어둔 예시입니다.
  hideWidget: () => ipcRenderer.invoke("widget:hide"),
  quitApp: () => ipcRenderer.invoke("app:quit"),

  // main process가 "상태가 바뀌었다"는 이벤트를 보내면 renderer가 화면을 갱신합니다.
  onStateUpdated: (callback) => {
    const listener = (_event, state) => callback(state);
    ipcRenderer.on("state:updated", listener);

    // renderer가 닫힐 때 이벤트 구독을 해제할 수 있게 정리 함수를 돌려줍니다.
    return () => ipcRenderer.removeListener("state:updated", listener);
  }
});
