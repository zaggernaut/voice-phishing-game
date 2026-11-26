# 같이 작업하는 법 (Unity 처음인 사람 기준)

목표는 하나입니다: **세 사람이 각자 작업해도 합칠 때 깨지지 않게.**
그래서 ① 폴더마다 주인이 있고 ② Unity 파일은 글자(YAML)로 저장하고 ③ 큰 파일은 Git LFS로 올리고 ④ 합치기 전에 자동 검사가 돕니다.

## 처음 한 번 (30분)

1. **Unity Hub** 설치 → 로그인(Personal 무료 라이선스) → Installs → Install Editor → **Unity 6000.6.10f1** (`unity/ProjectSettings/ProjectVersion.txt`에 적힌 버전과 같아야 함. 목록에 없으면 Archive 탭 또는 https://unity.com/releases/editor/archive 에서 6000.6.10f1).
   - 모듈은 **Web Build Support** 하나만 체크 (휴대폰 빌드는 승재만, Android Build Support는 선택)
2. **Git LFS** 설치: https://git-lfs.com → 터미널(또는 Git Bash)에서 `git lfs install`
3. 저장소 받기
   ```sh
   git clone https://github.com/zaggernaut/voice-phishing-game.git
   cd voice-phishing-game
   ```
   GitHub Desktop을 써도 됩니다(LFS 자동 지원).
4. **Smart Merge 연결**(Unity 장면·프리팹 충돌을 자동으로 합쳐 줌, 컴퓨터마다 한 번)
   - Mac / Git Bash: `bash tools/setup-unity-merge.sh`
   - Windows PowerShell: `powershell -ExecutionPolicy Bypass -File tools\setup-unity-merge.ps1`
5. Unity Hub → Projects → **Add → Add project from disk** → 저장소 안의 **`unity` 폴더** 선택 → 열기 (처음엔 몇 분 걸림)
6. 위쪽 메뉴에 **「누가 사기꾼」**이 보이면 성공. (승재만) **1. 처음 설정**을 한 번 누르고 생긴 파일을 커밋
7. ▶(Play) → 캡슐 다섯 명이 나오는 게임이 처음부터 끝까지 돌면 준비 끝

## 매일 하는 순서

```sh
git switch main && git pull                 # 1. 최신 받기
git switch -c feat/주희-pros-character      # 2. 오늘 할 일 가지 만들기 (feat/이름-주제)
#    … Unity에서 작업 …
python3 tools/check_project.py              # 3. 검사 (meta 빠짐, 대본 오류, 큰 파일)
git add unity/Assets/_Project/Art unity/Assets/_Project/Resources/Stage   # 4. 내 폴더만 담기
git commit -m "[E-3] 검찰 캐릭터 걷기 동작"
git push -u origin HEAD                     # 5. 올리고 GitHub에서 Pull Request
```

- **PR 하나 = 기능 하나.** 제목에 화면 ID(`[E-3]`, `[B-1]` 등). 반나절 이상 묵히지 말고 작게 자주 올립니다.
- PR은 승재가 확인 후 **Squash and merge**. 합쳐지면 각자 `git switch main && git pull` 후 새 가지에서 다음 일.
- `git add .` 대신 **내 폴더만** 담습니다. 다른 폴더가 바뀌어 있으면(Unity가 몰래 바꾼 것) `git restore <파일>`로 되돌립니다.

## 충돌을 막는 규칙 6개

1. **자기 폴더만 고친다.** 주인 표는 [CLAUDE.md 3장](CLAUDE.md#3-폴더와-주인-모두-assets_project-아래). 남의 폴더에 필요한 게 있으면 Issue로 부탁.
2. **`Main.unity`는 승재만 연다.** 각자 연습은 `Scenes/Sandbox_이름.unity`(빈 오브젝트 `NoGameRoot`를 두면 게임이 자동으로 안 켜짐).
3. **`.meta` 파일은 원본과 항상 같이** 커밋한다. 파일 이동·이름 바꾸기는 Unity Project 창 안에서만.
4. **`ProjectSettings/`, `Packages/`는 승재만** 바꾼다. 패키지 설치가 필요하면 Issue로.
5. 큰 파일(FBX, PNG, mp3, ttf)은 Git LFS가 자동으로 처리한다(`.gitattributes`). `git lfs install`만 해 두면 됨.
6. `script.json`은 손으로 고치지 않는다. 대본 md → `python3 tools/build_script_json.py docs/source/대사대본_v3.1.md`.

## 자동 검사 (GitHub Actions)

PR을 올리면 **unity-check**가 돕니다. 빨간 X가 뜨면 Details를 눌러 한국어 안내를 따르세요.
- `.meta` 빠짐 / 주인 없는 `.meta` / GUID 중복
- `script.json` 구조(5테마 × 3라운드 × 5줄, 사기꾼 1, 끊는 행동 2)
- `Library/`, `.env`, 50MB 넘는 일반 파일

Unity 컴파일과 Test Runner는 Unity 라이선스가 필요해서 자동으로 돌리지 않습니다. PR 전에 각자 Unity에서 Play + Test Runner를 눌러 확인하고 PR 양식에 체크합니다.

## AI(Claude Code, Cursor)에게 일 시킬 때

첫 마디로 이렇게 시작하면 규칙을 지킵니다:
> CLAUDE.md, TASKS.md, docs/screens.md를 먼저 읽고, 내 담당 폴더(○○)만 고쳐서 「…」를 해 줘. 에디터에서 할 일은 번호 목록으로 알려 줘.

## 충돌이 났을 때

- `.cs`·`.md`·`.json` 같은 글 파일: 평소처럼 고치면 됨(VS Code가 「Accept Both」 등 버튼을 보여 줌)
- `.unity`·`.prefab`: Smart Merge가 대부분 자동. 안 되면 **내 것 포기**가 가장 빠름 → `git checkout --theirs <파일>` 후 Unity에서 다시 작업
- 모르겠으면 그 상태로 멈추고 승재에게. `git push --force`는 하지 않습니다.

## 비밀 정보

`.env`, API 키(ElevenLabs 등), 개인정보, 실제 통화 녹음은 커밋하지 않습니다. 실수로 올렸으면 파일만 지우지 말고 키를 바로 폐기·재발급합니다.
