# 누가 사기꾼일까? — 어르신 보이스피싱 예방 게임

같은 직업 다섯 명이 한 마디씩 전화를 겁니다. 그중 한 명이 사기꾼입니다.
다 듣고 사기꾼을 고르면 「위험했던 한 마디」와 해설이 나오고, 3라운드 뒤에는 「이미 속았다면」 할 일을 순서대로 맞춥니다.

- 엔진: **Unity 6000.6.10f1** (팀 전원 같은 버전), 휴대폰 가로 화면 WebGL, 데모 영상은 PC 녹화
- 프로젝트 위치: [`unity/`](unity) — Unity Hub에서 이 폴더를 엽니다
- 처음 왔다면: **[CONTRIBUTING.md](CONTRIBUTING.md)** → **[TASKS.md](TASKS.md)**(누가 무엇을)
- AI 작업 규칙: [CLAUDE.md](CLAUDE.md) · 화면 44개와 코드 위치: [docs/screens.md](docs/screens.md) · 결정 기록: [docs/decisions.md](docs/decisions.md)

## 구조

```
unity/Assets/_Project/
  Scripts/Core/      연결부(IStage·IVoice·IContent), 섞기, 채점, 시간 규칙, 가짜 무대·음성   (승재)
  Scripts/Flow/      GameRoot(시작점), GameFlow(화면 흐름)                                  (승재)
  Scripts/UI/        화면 코드(UI Toolkit, C#)                                             (승재)
  Scripts/Stage/     StageView: 캐릭터 프리팹·애니메이터 연결                                (강주희)
  Scripts/Content/   ContentDB(대본), VoicePlayer(음성)                                    (이지원)
  Scripts/Editor/    상단 메뉴 「누가 사기꾼」                                               (승재)
  Scripts/Tests/     EditMode 테스트                                                       (모두)
  Resources/Content/script.json   대본 데이터(자동 생성)
  Resources/Audio/   mp3                                                                   (이지원)
  Resources/Stage/   Char_{테마}_{1~5}.prefab, Room.prefab                                  (강주희)
  Resources/Fonts/   GameSans = Pretendard (쓰는 글자만), GameRound = 나눔스퀘어라운드
tools/               대본 → json, 글꼴 줄이기, 검사, Smart Merge 연결
docs/                화면 표, 결정 기록, 대본 원본
game/                예전 React 시험판(더 이상 쓰지 않음)
```

## 지금 되는 것

에셋 없이도 처음(L-0)부터 테마 결과(G-e)까지 44개 화면이 모두 돕니다. 캐릭터는 캡슐, 음성은 자막 시간 기다림으로 대신하고,
`Resources/Stage/Char_pros_1.prefab`(자리별 1~5)이나 `Resources/Audio/pros_r1_s1.mp3`를 넣으면 그 부분만 진짜로 바뀝니다.

시연용 단축키(PC): `F1` 대본 순서 고정 + 테마 화면에서 `1·2·3`으로 시작 라운드, `F2` 음성 실패(B-4) 흉내, `N` 지금 음성 건너뛰기.
