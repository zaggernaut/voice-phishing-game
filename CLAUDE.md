# 누가 사기꾼일까? — AI 작업 규칙 (Unity 6)

이 파일은 이 저장소에서 일하는 모든 AI(Claude Code, Cursor 등)가 작업 전에 읽는 규칙이다.
Cursor를 쓰면 같은 내용을 `AGENTS.md`로도 둔다. 사람이 읽어도 된다.
**이 팀은 Unity를 처음 쓴다.** 에디터에서 손으로 해야 하는 일은 반드시 번호 목록으로 단계별로 알려 준다.

## 1. 무엇을 만드나

어르신(60대 이상)을 위한 보이스피싱 예방 게임. Unity 6로 만들어 WebGL로 배포하고, 휴대폰 브라우저에서 가로 화면, 손가락 터치로만 조작한다. 데모 영상은 PC 빌드로 녹화해도 된다.

- 테마 5개(검찰·경찰 `pros`, 은행·대출 `bank`, 카드사 `card`, 택배·등기 `deli`, 공공기관 `pub`) × 라운드 3개.
- 라운드마다 같은 직업의 5명(테마마다 서로 다른 캐릭터 5개)이 한 사람씩 한 마디(음성 + 자막). 진짜 직원 4명 + 사기꾼 1명. 역할(대사 순서)은 섞고, 자리마다 그 대사 목소리와 같은 성별의 캐릭터를 세운다(`Resources/Casting.json`, `Core/Casting`).
- 다 들은 뒤 사기꾼 1명을 고르면 바로 채점: 위험했던 말 + 해설 + 「끊고, 확인하고, 알린다.」
- 3라운드 뒤 「이미 속았다면」 카드 3장 순서 맞추기, 그 뒤 테마 결과.
- 화면은 44개이고 `docs/screens.md`에 화면 ID와 그 화면을 그리는 코드 위치가 있다. **화면 ID가 기준이다.**
- Unity 프로젝트는 저장소의 `unity/` 폴더다. `game/`(React)은 예전 시험판이라 고치지 않는다.

## 2. 구조 원칙 (에디터 수작업을 줄이는 방향)

| 용도 | 쓰는 것 |
| --- | --- |
| Unity | **6000.6.10f1** (`unity/ProjectSettings/ProjectVersion.txt`의 버전 그대로, 팀 전원 같은 버전), 내장 렌더 파이프라인(Built-in) |
| 화면(UI) | **UI Toolkit을 C# 코드로** 만든다(`Scripts/UI/`, 색·크기는 `Ui.cs`, 문구는 `Txt`). UXML·uGUI(Canvas) 쓰지 않음 |
| 화면 흐름 | C# 상태 기계 하나 (`Scripts/Flow/GameFlow.cs`). enum 상태 + `GoTo(state)` |
| 비동기 | 코루틴 또는 `Awaitable` (Unity 6 기본) |
| 데이터 | `Resources/Content/script.json` → `JsonUtility`로 읽음 |
| 음성 | `AudioSource` 하나 + `Resources/Audio/*.mp3` |
| 글꼴 | 본문 `Resources/Fonts/GameSans-Medium·Bold.ttf`(Pretendard), 제목·버튼 `GameRound-ExtraBold.ttf`(나눔스퀘어라운드) (쓰는 글자만 남긴 판, 새 글자가 생기면 `tools/make_fonts.py`) |
| 테스트 | Unity Test Framework (EditMode) — 채점, 섞기, 데이터 검사 |

- **씬은 `Main.unity` 하나.** 씬에는 카메라와 `GameRoot` 오브젝트만 둔다. `GameRoot.cs`가 실행될 때 `Resources`에서 프리팹·데이터를 불러와 무대·음성·화면을 코드로 만든다. 씬이 비어 있어도 Play 하면 `GameRoot`가 저절로 생긴다.
- **인스펙터에서 끌어다 연결하는 방식(드래그 참조)은 쓰지 않는다.** 필요한 건 코드에서 `Resources.Load`나 `GetComponent`로 찾는다.
- 새 패키지(Asset Store, Package Manager)가 필요하면 설치하지 말고 PR 설명에 이유를 적어 승재의 확인을 받는다.

## 3. 폴더와 주인 (모두 `Assets/_Project/` 아래)

| 폴더 | 주인 | 내용 |
| --- | --- | --- |
| `Scenes/Main.unity` | 승재만 | 실제 게임 씬 |
| `Scenes/Sandbox_*.unity` | 각자 | 자기 기능을 혼자 돌려 보는 연습용 씬 |
| `Scripts/Core/` | 승재만 | 연결부(`IStage`, `IVoice`, `IContent`), 섞기(`RoundShuffler`), 채점(`Scoring`), 시간 규칙(`Timing`), `Mocks/`(가짜 무대·가짜 음성) |
| `Scripts/Flow/`, `Scripts/UI/`, `UI/` | 승재 | `GameRoot`, `GameFlow`, 화면 코드 |
| `Scripts/Stage/`, `Art/`, `Resources/Stage/` | 강주희 | `StageView`(가짜 무대를 상속), FBX, 프리팹, 애니메이터 |
| `Scripts/Content/`, `Resources/Content/`, `Resources/Audio/`, `tools/content_extra.json` | 이지원 | `ContentDB`, `VoicePlayer`, `script.json`, mp3 |
| `Scripts/Editor/` | 승재 | 상단 메뉴 「누가 사기꾼」(처음 설정, 대본·음성 검사) |
| `Scripts/Tests/` | 모두 | 테스트 |
| `docs/` (저장소 루트) | 모두 | 명세, 스토리, 결정 기록(`decisions.md`에 한 줄씩) |

**자기 폴더 밖의 파일은 고치지 않는다.** 특히 `Main.unity`는 승재만 연다. 다른 사람 폴더에 고칠 게 필요하면 GitHub 이슈를 연다.

## 4. 연결부 (Scripts/Core)

세 사람은 아래 세 인터페이스로만 서로를 부른다. 흐름 코드는 무대나 음성의 내부를 몰라도 된다.

- `IStage` (강주희 구현, `StageView`)
  - `LoadTheme(themeId)` → 그 테마의 캐릭터 5명을 자리에 배치
  - `PlayEntrance()` (끝나면 완료) → E-2·E-3 문 열림과 입장
  - `SetSpeaker(int? slot)` → 그 자리만 밝게 + 말하기 동작. null이면 모두 대기
  - `SetSelectable(bool)` / `SetSelected(int? slot)` → C 화면 표시
  - `Reveal(int scamSlot, int pickedSlot)` → D 화면 공개 동작
  - `GetSlotAnchor(int slot)` → 발밑 월드 좌표. 이름표와 자막을 캐릭터 밑에 붙일 때 쓴다
  - `Clear()` → 캐릭터와 표시 지우기
- `IVoice` (이지원 구현, `VoicePlayer`)
  - `Play(audioId, 자막글, onEnd)` → 끝나면 `onEnd(true)`, 실패하면 `onEnd(false)`. `Pause()`, `Resume()`, `Stop()`
  - 파일이 **있는데** 3초 안에 소리가 안 나면 실패 → 흐름은 B-4 자막 모드로 간다
  - 파일이 **아직 없으면** 가짜 음성처럼 자막 길이만큼 기다린 뒤 성공(개발 중에도 끝까지 돌게)
- `IContent` (이지원 구현, `ContentDB`)
  - `GetTheme(themeId)` → 이름, 직업 이름표, 한 줄 설명, 라운드 3개, 사후 대처
  - 라운드 = 상황 안내, 해설, 대사 5줄(대사 번호 `no`, 글 `text`, 역할 `kind` = `scam | hangup | info`, 위험 구절 `danger`)
  - `script.json`은 손으로 고치지 않는다. 대본 md를 고친 뒤 `python3 tools/build_script_json.py docs/source/대사대본_v3.1.md`

가짜 구현(`Scripts/Core/Mocks/`)이 항상 있다. 가짜 무대 = 캡슐 5개와 상자로 만든 방·문, 가짜 음성 = 공백·문장부호를 뺀 글자 수 × 0.3초(최소 4초) 기다린 뒤 성공.
진짜 구현은 가짜를 **상속**해서 바꾸고 싶은 부분만 고친다(`StageView : MockStage`, `VoicePlayer : MockVoice`). 그래서 에셋이 일부만 있어도 나머지는 가짜로 돈다.
진짜가 없어도 `Main.unity`에서 Play를 누르면 게임 전체가 돌아가야 한다.

## 5. 반드시 지킬 규칙

1. **작업 전에 읽는다:** `docs/screens.md`의 해당 화면 ID, `Scripts/Core`의 인터페이스, `docs/decisions.md`.
2. **명세에 없는 동작을 지어내지 않는다.** 애매하면 추측하지 말고 사람에게 묻는다. 답은 `docs/decisions.md`에 한 줄로 남긴다.
3. **대사·안내 문구를 코드에 직접 쓰지 않는다.** 모두 `script.json`에서 읽는다. 테마 5개가 같은 코드로 돌아야 한다.
4. **화면 이동은 `GameFlow`로만 한다.** 화면 컨트롤러는 이벤트(`Pick`, `Confirm`, `Replay` 등)만 보낸다.
5. **에디터에서 손으로 할 일이 생기면** 코드와 함께 「1. Project 창에서 … 2. Inspector에서 …」처럼 번호 목록으로 알려 준다. 가능하면 Editor 스크립트(메뉴 항목)로 자동화한다.
6. **어르신 기준 화면(1920×1080 기준):** 자막 72px, 본문 56px 이상, 버튼 높이 140px 이상(손가락 약 1cm). 정답·오답은 색과 ○·×를 함께 쓴다. 버튼 문구는 명세 그대로.
7. **소리:** 첫 소리는 S01 [시작]을 누른 뒤에만 낸다. 일시정지·그만두기·세로 돌림이 겹치면 「멈춘 이유」를 모두 풀어야 다시 재생한다. `Time.timeScale`은 건드리지 않는다.
8. **PR 하나 = 기능 하나.** 커밋과 PR 제목에 화면 ID를 넣는다. 예: `[B-2] 다시 듣기`.
9. **끝내기 전 확인:** Console에 빨간 오류 없음, Test Runner(EditMode) 통과, `python3 tools/check_project.py` 통과, Play로 직접 눌러 본 캡처 한 장을 PR에 붙인다.
10. **`.meta` 파일은 항상 원본과 같이 커밋한다.** 파일을 옮기거나 이름을 바꿀 때는 Unity Project 창 안에서 한다(탐색기·Finder에서 하면 연결이 끊긴다).

## 6. 파일 이름 규칙

- 음성(`Resources/Audio/`): `{테마}_r{라운드}_s{대사번호}.mp3` (대사 번호 = 대본 표의 순서, 화면 자리와 다를 수 있음), 상황 안내 `{테마}_r{n}_sit.mp3`, 해설 `{테마}_r{n}_exp.mp3`, 사후 대처 `{테마}_care.mp3`, 고정 안내 `sys_{키}.mp3`. mp3, 모노, 128kbps. 코드에서는 확장자 없이 `Resources.Load<AudioClip>("Audio/pros_r1_s3")`.
- 캐릭터(`Art/`): `char_{테마}_{1~5}.fbx`(T자세, 미터 단위, 앞이 +Z, 1.5만 삼각형 이하, Humanoid). 동작은 Mixamo 「Without Skin」으로 `anim_idle`, `anim_talk`, `anim_walk`, `anim_nod`, `anim_reveal`. 프리팹은 `Resources/Stage/Char_{테마}_{자리}.prefab`(자리 = 화면 왼쪽부터 1~5). 자리별 프리팹이 없으면 `Char_{테마}.prefab` 하나를 다섯 자리에 쓰고, 그것도 없으면 캡슐.
- 애니메이터 파라미터는 `Walk`(bool), `Talk`(bool), `Nod`(trigger), `Reveal`(trigger) 네 개로 고정.

## 7. 빌드

- 메뉴 「누가 사기꾼 → 1. 처음 설정」이 압축(Brotli + Decompression Fallback)·가로 화면을 맞춘다. 빌드는 File → Build Profiles → Web.
- 휴대폰 확인용 빌드는 하루 한 번(시간이 오래 걸림). itch.io 비공개 페이지에 올려 링크로 연다.

## 8. 시연용 숨은 단축키 (PC 녹화)

- `F1` 시연 모드 켜기/끄기: 섞지 않고 대본 순서 그대로(사기꾼 자리 = 대본 번호). 테마 고르기 화면에서 `1`·`2`·`3`을 누르면 그 라운드부터 시작
- `F2` 음성 실패 흉내(B-4 확인)
- `N` 지금 나오는 음성 건너뛰기(리허설용)
