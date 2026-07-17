// renderer.js는 index.html 안에서 실행됩니다.
// 여기서는 화면에 보이는 DOM을 조작하고, preload가 열어준 window.doingNow API로 main process와 대화합니다.

// 자주 사용할 HTML 요소를 처음에 찾아서 객체로 묶어둡니다.
// 매번 document.querySelector를 반복하지 않아도 되어 코드가 읽기 쉬워집니다.
const elements = {
  widget: document.querySelector("#widget"),
  emoji: document.querySelector("#emoji"),
  activity: document.querySelector("#activity"),
  memo: document.querySelector("#memo")
};

// 화면이 처음 뜰 때 잠깐 보여줄 기본값입니다.
// 실제 값은 loadInitialState()에서 JSON 저장 데이터를 불러와 덮어씁니다.
let state = {
  activity: "자료구조 공부",
  memo: "오늘은 스택/큐 정리",
  emoji: "📚"
};

function renderState() {
  // state 객체의 값을 실제 HTML 텍스트에 반영합니다.
  // renderer의 가장 기본 역할은 "데이터를 화면에 그리는 것"이라고 보면 됩니다.
  elements.emoji.textContent = state.emoji;
  elements.activity.textContent = `현재 ${state.activity}하는 중!`;
  elements.memo.textContent = state.memo || "작게라도 계속 가는 중";
}

async function loadInitialState() {
  // window.doingNow는 preload.js에서 노출한 안전한 API입니다.
  // 내부적으로는 main.js의 "state:get" IPC 핸들러가 실행됩니다.
  state = await window.doingNow.getState();
  renderState();
}

elements.widget.addEventListener("dblclick", () => {
  // IPC는 renderer와 main이 메시지를 주고받는 통신 방식입니다.
  // 위젯 화면은 설정 창을 직접 만들 수 없으므로 main process에 요청합니다.
  window.doingNow.openSettings();
});

window.doingNow.onStateUpdated((nextState) => {
  // 설정 창에서 저장하면 main.js가 state:updated 이벤트를 보내고,
  // 위젯은 그 새 값을 받아 즉시 화면을 다시 그립니다.
  state = nextState;
  renderState();
});

// 파일이 로드되면 저장된 상태를 읽어 첫 화면을 완성합니다.
loadInitialState();
