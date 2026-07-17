const fs = require("fs");
const path = require("path");

// storage.js는 저장/불러오기만 담당하는 작은 모듈입니다.
// main.js에서 require("./storage")로 가져다 씁니다.

// 저장 파일이 아직 없거나 깨졌을 때 사용할 기본 상태입니다.
const defaultState = {
  activity: "자료구조 공부",
  memo: "오늘은 스택/큐 정리",
  emoji: "📚"
};

function getStoragePath(app) {
  // app.getPath("userData")는 운영체제별 앱 데이터 폴더를 알려줍니다.
  // macOS 예: ~/Library/Application Support/doing-now/doing-now-state.json
  return path.join(app.getPath("userData"), "doing-now-state.json");
}

function normalizeState(nextState = {}) {
  // 저장하기 전, 또는 저장 파일에서 읽은 뒤 데이터 모양을 정리합니다.
  // 예를 들어 activity가 비어 있으면 기본값으로 바꾸고, 문자열 앞뒤 공백은 제거합니다.
  return {
    activity: String(nextState.activity || defaultState.activity).trim(),
    memo: String(nextState.memo || "").trim(),
    emoji: String(nextState.emoji || defaultState.emoji).trim() || defaultState.emoji
  };
}

function loadState(app) {
  const filePath = getStoragePath(app);

  try {
    // 처음 실행하면 저장 파일이 없으므로 기본값을 그대로 돌려줍니다.
    if (!fs.existsSync(filePath)) {
      return { ...defaultState };
    }

    // JSON 파일을 문자열로 읽고, JSON.parse로 JavaScript 객체로 바꿉니다.
    const raw = fs.readFileSync(filePath, "utf8");
    return normalizeState({ ...defaultState, ...JSON.parse(raw) });
  } catch (error) {
    // 저장 파일이 손상되어도 앱은 기본값으로 계속 실행되게 합니다.
    console.error("Failed to load state. Falling back to defaults.", error);
    return { ...defaultState };
  }
}

function saveState(app, nextState) {
  const filePath = getStoragePath(app);
  const state = normalizeState(nextState);

  // userData 폴더가 없을 수도 있으니 recursive 옵션으로 필요한 폴더를 만듭니다.
  fs.mkdirSync(path.dirname(filePath), { recursive: true });

  // JSON.stringify의 세 번째 인자 2는 파일을 사람이 읽기 좋게 들여쓰기합니다.
  fs.writeFileSync(filePath, JSON.stringify(state, null, 2), "utf8");

  return state;
}

// 다른 파일에서 이 함수들을 require로 가져갈 수 있게 내보냅니다.
module.exports = {
  defaultState,
  getStoragePath,
  loadState,
  saveState
};
