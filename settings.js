// settings.js는 settings.html 안에서 실행됩니다.
// 역할은 입력값 읽기, 미리보기 갱신, 저장 요청 보내기입니다.

// 설정 폼과 입력 요소들을 미리 찾아둡니다.
const form = document.querySelector("#settingsForm");
const emojiInput = document.querySelector("#emojiInput");
const activityInput = document.querySelector("#activityInput");
const memoInput = document.querySelector("#memoInput");
const previewEmoji = document.querySelector("#previewEmoji");
const previewActivity = document.querySelector("#previewActivity");
const previewMemo = document.querySelector("#previewMemo");

function readForm() {
  // 현재 input에 들어 있는 값을 하나의 상태 객체로 모읍니다.
  // trim()은 앞뒤 공백을 제거해서 빈 값 저장을 줄여줍니다.
  return {
    emoji: emojiInput.value.trim() || "📚",
    activity: activityInput.value.trim() || "자료구조 공부",
    memo: memoInput.value.trim()
  };
}

function fillForm(state) {
  // 저장된 상태를 설정 창 input에 채워 넣습니다.
  // 앱을 다시 켰을 때 마지막 설정이 보이는 이유가 이 함수 흐름입니다.
  emojiInput.value = state.emoji;
  activityInput.value = state.activity;
  memoInput.value = state.memo;
  renderPreview();
}

function renderPreview() {
  // 사용자가 입력하는 중에도 아래 미리보기 영역을 바로 갱신합니다.
  const state = readForm();
  previewEmoji.textContent = state.emoji;
  previewActivity.textContent = `현재 ${state.activity}하는 중!`;
  previewMemo.textContent = state.memo || "작게라도 계속 가는 중";
}

async function loadInitialState() {
  // 처음 설정 창이 열리면 main process에서 현재 저장 상태를 받아옵니다.
  const state = await window.doingNow.getState();
  fillForm(state);
}

// input 이벤트는 글자가 바뀔 때마다 발생합니다.
// 그래서 타이핑하는 즉시 미리보기를 바꿀 수 있습니다.
form.addEventListener("input", renderPreview);

form.addEventListener("submit", async (event) => {
  // form은 기본적으로 submit 시 페이지를 새로고침하려고 합니다.
  // 데스크톱 앱에서는 새로고침 없이 저장만 해야 하므로 기본 동작을 막습니다.
  event.preventDefault();

  // 설정 저장은 preload를 통해 main process에 요청합니다.
  // main process가 JSON 파일에 저장하고, 열린 창들에 state:updated 이벤트를 뿌립니다.
  const savedState = await window.doingNow.saveState(readForm());
  fillForm(savedState);
});

// 다른 창에서 상태가 바뀌는 경우에도 설정 창 내용을 최신 상태로 맞춥니다.
window.doingNow.onStateUpdated(fillForm);

loadInitialState();
